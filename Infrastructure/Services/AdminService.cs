using Application.DTOs.Admin;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Infrastructure.Data;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services {
    public class AdminService(AppDbContext dbContext, UserManager<ApplicationUser> userManager) : IAdminService {
        public async Task<IEnumerable<EmpresaAdminDto>> GetAllEmpresasAsync() {
            List<Empresa> empresas = await dbContext.Empresas.IgnoreQueryFilters().OrderBy(e => e.Nome).ToListAsync();
            var result = new List<EmpresaAdminDto>();
            foreach (var e in empresas)
                result.Add(await ToDto(e));
            return result;
        }

        public async Task<EmpresaAdminDto?> GetEmpresaAsync(Guid id) {
            Empresa? e = await dbContext.Empresas.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == id);
            return e is null ? null : await ToDto(e);
        }

        public async Task AlterarPlanoAsync(Guid empresaId, AlterarPlanoAdminDto dto) {
            Empresa empresa = await dbContext.Empresas.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == empresaId)
                ?? throw new DomainException("Empresa não encontrada.");

            empresa.AtualizarPlano(dto.Plano, dto.DataVencimento);

            var pagamento = new Pagamento(empresaId, dto.Plano, dto.Valor, dto.Referencia, dto.DataVencimento);
            pagamento.Pagar();
            dbContext.Pagamentos.Add(pagamento);

            await dbContext.SaveChangesAsync();
        }

        public async Task DefinirLimitesExtrasAsync(Guid empresaId, DefinirLimitesExtrasDto dto) {
            Empresa empresa = await dbContext.Empresas.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == empresaId)
                ?? throw new DomainException("Empresa não encontrada.");

            empresa.DefinirLimitesExtras(dto.LimiteVeiculosExtra, dto.LimiteUsuariosExtra, dto.LimiteMotoristasExtra);
            await dbContext.SaveChangesAsync();
        }

        public async Task ReativarAsync(Guid empresaId) {
            Empresa empresa = await dbContext.Empresas.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == empresaId)
                ?? throw new DomainException("Empresa não encontrada.");
            empresa.Reativar();
            await dbContext.SaveChangesAsync();
        }

        public async Task SuspenderAsync(Guid empresaId) {
            Empresa empresa = await dbContext.Empresas.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == empresaId)
                ?? throw new DomainException("Empresa não encontrada.");
            empresa.Suspender();
            await dbContext.SaveChangesAsync();
        }

        public async Task CancelarAsync(Guid empresaId) {
            Empresa empresa = await dbContext.Empresas.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == empresaId)
                ?? throw new DomainException("Empresa não encontrada.");
            empresa.Cancelar();
            await dbContext.SaveChangesAsync();
        }

        public async Task ConfirmarPagamentoAsync(Guid empresaId, Guid pagamentoId) {
            Pagamento pagamento = await dbContext.Pagamentos.IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.Id == pagamentoId && p.EmpresaId == empresaId)
                ?? throw new DomainException("Pagamento não encontrado.");
            pagamento.Pagar();
            await dbContext.SaveChangesAsync();
        }

        private async Task<EmpresaAdminDto> ToDto(Empresa e) {
            int totalVeiculos = await dbContext.Veiculos.IgnoreQueryFilters().CountAsync(v => v.EmpresaId == e.Id);
            int totalUsuarios = await userManager.Users.CountAsync(u => u.EmpresaId == e.Id && u.Ativo && u.MotoristaId == null);
            int totalMotoristas = await dbContext.Motoristas.IgnoreQueryFilters().CountAsync(m => m.EmpresaId == e.Id && m.Status == StatusMotorista.Ativo);
            return new EmpresaAdminDto(
                e.Id, e.Nome, e.NomeFantasia, e.CNPJ, e.Email, e.Telefone,
                e.Plano, e.Status, e.DataVencimentoPlano, e.PlanoAtivo,
                e.LimiteVeiculosEfetivo, e.LimiteUsuariosEfetivo, e.LimiteMotoristasEfetivo,
                e.LimiteMotoristasExtra, e.LimiteVeiculosExtra, e.LimiteUsuariosExtra,
                totalVeiculos, totalUsuarios, totalMotoristas
            );
        }
    }
}
