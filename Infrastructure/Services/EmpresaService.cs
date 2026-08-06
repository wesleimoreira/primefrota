using Application.DTOs.Empresas;
using Application.DTOs.Pagamentos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Infrastructure.Data;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.Services {
    public class EmpresaService(AppDbContext dbContext, ITenantService tenantService, UserManager<ApplicationUser> userManager, IHostEnvironment environment, IHttpContextAccessor httpContextAccessor) : IEmpresaService {
        private static readonly string[] _extensoesPermitidas = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
        private static readonly string[] _dominiosReservados = ["primefrota.com.br"];
        private const long MaxTamanhoBytes = 2 * 1024 * 1024; // 2 MB
        public async Task<EmpresaResponseDto> CadastrarAsync(CadastrarEmpresaDto dto) {
            string emailDomain = dto.Email.Split('@').Last().ToLowerInvariant();
            DomainException.When(_dominiosReservados.Contains(emailDomain), "Este domínio é reservado e não pode ser usado para cadastro.");

            bool cnpjExistente = await dbContext.Empresas.IgnoreQueryFilters().AnyAsync(e => e.CNPJ == dto.CNPJ);
            DomainException.When(cnpjExistente, "Já existe uma empresa cadastrada com este CNPJ.");

            bool emailExistente = await dbContext.Empresas.IgnoreQueryFilters().AnyAsync(e => e.Email == dto.Email);
            DomainException.When(emailExistente, "Já existe uma empresa cadastrada com este e-mail.");

            var empresa = new Empresa(dto.Nome, dto.NomeFantasia, dto.CNPJ, dto.Email);
            dbContext.Empresas.Add(empresa);
            await dbContext.SaveChangesAsync();

            var adminUser = new ApplicationUser {
                UserName = dto.Email,
                Email = dto.Email,
                EmailConfirmed = true,
                Nome = dto.AdminNome,
                Ativo = true,
                EmpresaId = empresa.Id
            };

            IdentityResult result = await userManager.CreateAsync(adminUser, dto.AdminSenha);
            if (!result.Succeeded) {
                dbContext.Empresas.Remove(empresa);
                await dbContext.SaveChangesAsync();
                string? erros = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new DomainException($"Erro ao criar usuário administrador: {erros}");
            }

            await userManager.AddToRoleAsync(adminUser, "Admin");

            return ToDto(empresa);
        }

        public async Task<EmpresaResponseDto?> GetByIdAsync(Guid id) {
            Empresa? empresa = await dbContext.Empresas.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == id);
            return empresa is null ? null : ToDto(empresa);
        }

        public async Task<EmpresaResponseDto> GetMinhaEmpresaAsync() {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");
            Empresa empresa = await dbContext.Empresas.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == empresaId) ?? throw new DomainException("Empresa não encontrada.");
            return await ToDtoAsync(empresa);
        }

        public async Task AtualizarPerfilAsync(AtualizarPerfilEmpresaDto dto) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");
            Empresa empresa = await dbContext.Empresas.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == empresaId) ?? throw new DomainException("Empresa não encontrada.");
            empresa.AtualizarPerfil(dto.Nome, dto.NomeFantasia, dto.Telefone, dto.CorPrimaria);
            await dbContext.SaveChangesAsync();
        }

        public async Task AlterarPlanoClienteAsync(AlterarPlanoClienteDto dto) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");
            Empresa empresa = await dbContext.Empresas.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == empresaId) ?? throw new DomainException("Empresa não encontrada.");
            empresa.AlterarPlanoSelfService(dto.Plano, dto.LimiteVeiculosExtra, dto.LimiteUsuariosExtra, dto.LimiteMotoristasExtra);
            await dbContext.SaveChangesAsync();
        }

        public async Task<string> UploadLogoAsync(Stream arquivo, string nomeArquivo, long tamanho) {
            DomainException.When(tamanho > MaxTamanhoBytes, "A imagem deve ter no máximo 2 MB.");

            string ext = Path.GetExtension(nomeArquivo).ToLowerInvariant();
            DomainException.When(!_extensoesPermitidas.Contains(ext), "Formato não suportado. Use JPG, PNG, GIF ou WEBP.");

            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");
            Empresa empresa = await dbContext.Empresas.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == empresaId) ?? throw new DomainException("Empresa não encontrada.");

            // Remove logo anterior se existir
            if (!string.IsNullOrWhiteSpace(empresa.LogoUrl)) {
                try {
                    var oldUri = new Uri(empresa.LogoUrl);
                    string oldRelative = oldUri.AbsolutePath.TrimStart('/');
                    string oldPhysical = Path.Combine(environment.ContentRootPath, "uploads",
                        oldRelative.Replace('/', Path.DirectorySeparatorChar));
                    if (File.Exists(oldPhysical))
                        File.Delete(oldPhysical);
                }
                catch { /* ignora falha na remoção do arquivo antigo */ }
            }

            // Cria diretório e salva o arquivo
            string pasta = Path.Combine(environment.ContentRootPath, "uploads", "logos", empresaId.ToString());
            Directory.CreateDirectory(pasta);

            string fileName = $"{Guid.NewGuid()}{ext}";
            string physicalPath = Path.Combine(pasta, fileName);

            await using (var fs = new FileStream(physicalPath, FileMode.Create))
                await arquivo.CopyToAsync(fs);

            // Monta a URL pública
            HttpRequest request = httpContextAccessor.HttpContext!.Request;
            string logoUrl = $"{request.Scheme}://{request.Host}/uploads/logos/{empresaId}/{fileName}";

            empresa.AtualizarLogo(logoUrl);
            await dbContext.SaveChangesAsync();

            return logoUrl;
        }

        public async Task<IEnumerable<PagamentoResponseDto>> GetPagamentosAsync() {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");
            List<Pagamento> pagamentos = await dbContext.Pagamentos.IgnoreQueryFilters().Where(p => p.EmpresaId == empresaId).OrderByDescending(p => p.DataVencimento).ToListAsync();
            return pagamentos.Select(ToDto);
        }

        private async Task<EmpresaResponseDto> ToDtoAsync(Empresa e) {
            int totalVeiculos = await dbContext.Veiculos.CountAsync(v => v.EmpresaId == e.Id);
            int totalUsuarios = await userManager.Users.CountAsync(u => u.EmpresaId == e.Id && u.Ativo && u.MotoristaId == null);
            int totalMotoristas = await dbContext.Motoristas.CountAsync(m => m.EmpresaId == e.Id && m.Status == StatusMotorista.Ativo);
            return ToDto(e, totalVeiculos, totalUsuarios, totalMotoristas);
        }

        private static EmpresaResponseDto ToDto(Empresa e, int totalVeiculos = 0, int totalUsuarios = 0, int totalMotoristas = 0) => new(
            e.Id,
            e.Nome,
            e.NomeFantasia,
            e.CNPJ,
            e.Email,
            e.Telefone,
            e.LogoUrl,
            e.CorPrimaria,
            e.Plano,
            e.Status,
            e.DataVencimentoPlano,
            e.PlanoAtivo,
            e.LimiteVeiculosExtra,
            e.LimiteUsuariosExtra,
            e.LimiteMotoristasExtra,
            e.LimiteVeiculosEfetivo,
            e.LimiteUsuariosEfetivo,
            e.LimiteMotoristasEfetivo,
            totalVeiculos,
            totalUsuarios,
            totalMotoristas
        );

        private static PagamentoResponseDto ToDto(Pagamento p) => new(
            p.Id,
            p.Plano,
            p.Valor,
            p.Referencia,
            p.DataVencimento,
            p.DataPagamento,
            p.Status
        );
    }
}
