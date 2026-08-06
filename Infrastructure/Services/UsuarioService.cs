using Application.DTOs.Usuarios;
using Application.Interfaces;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Plans;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services {
    public class UsuarioService(UserManager<ApplicationUser> userManager, ITenantService tenantService, IFrotaQueryRepository query) : IUsuarioService {
        public async Task<UsuarioResponseDto> CreateAsync(CreateUsuarioDto dto) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");

            if (dto.Perfil == PerfilUsuario.Admin)
                throw new DomainException("Não é permitido criar usuários com perfil Administrador.");

            if (dto.Perfil == PerfilUsuario.Master)
                throw new DomainException("Não é permitido criar usuários com perfil Master.");

            string[] dominiosReservados = ["primefrota.com.br"];
            string domain = dto.Email.Split('@').Last().ToLowerInvariant();
            if (dominiosReservados.Contains(domain))
                throw new DomainException("Este domínio é reservado e não pode ser usado para cadastro.");

            if (dto.MotoristaId == null) {
                (TipoPlano plano, _, int totalUsuarios, _) = await query.GetContadoresLimiteAsync();
                (_, int Usuarios, _) = PlanLimits.Get(plano);
                DomainException.When(totalUsuarios >= Usuarios, $"Limite atingido: o plano {plano} permite até {Usuarios} usuário(s). " + "Para adicionar mais usuários, faça upgrade do plano.");
            }

            ApplicationUser? existente = await userManager.FindByEmailAsync(dto.Email);
            DomainException.When(existente != null, "Já existe um usuário com este e-mail.");

            var user = new ApplicationUser {
                UserName = dto.Email,
                Email = dto.Email,
                EmailConfirmed = true,
                Nome = dto.Nome,
                PhoneNumber = dto.Telefone,
                Ativo = true,
                EmpresaId = empresaId,
                MotoristaId = dto.MotoristaId
            };

            IdentityResult result = await userManager.CreateAsync(user, dto.Senha);
            if (!result.Succeeded)
                throw new DomainException(string.Join("; ", result.Errors.Select(e => e.Description)));

            await userManager.AddToRoleAsync(user, dto.Perfil.ToString());

            return await ToDto(user);
        }

        public async Task<UsuarioResponseDto?> GetByIdAsync(string id) {
            ApplicationUser? user = await userManager.FindByIdAsync(id);
            return user is null ? null : await ToDto(user);
        }

        public async Task<IEnumerable<UsuarioResponseDto>> GetAllAsync() {
            Guid? empresaId = tenantService.GetEmpresaId();
            IQueryable<ApplicationUser> query = empresaId.HasValue ? userManager.Users.Where(u => u.EmpresaId == empresaId.Value) : userManager.Users;

            List<ApplicationUser> users = await query.ToListAsync();

            var result = new List<UsuarioResponseDto>();
            foreach (ApplicationUser user in users)
                result.Add(await ToDto(user));

            return result;
        }

        public async Task UpdateAsync(string id, UpdateUsuarioDto dto) {
            ApplicationUser user = await userManager.FindByIdAsync(id) ?? throw new DomainException("Usuário não encontrado.");

            user.Nome = dto.Nome;
            user.PhoneNumber = dto.Telefone;

            IdentityResult result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new DomainException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        public async Task DesativarAsync(string id) {
            ApplicationUser user = await userManager.FindByIdAsync(id) ?? throw new DomainException("Usuário não encontrado.");

            IList<string> roles = await userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
                throw new DomainException("O Administrador não pode ser desativado.");

            user.Ativo = false;
            await userManager.UpdateAsync(user);
        }

        public async Task AtivarAsync(string id) {
            ApplicationUser user = await userManager.FindByIdAsync(id) ?? throw new DomainException("Usuário não encontrado.");

            user.Ativo = true;
            await userManager.UpdateAsync(user);
        }

        public async Task DeleteAsync(string id) {
            ApplicationUser user = await userManager.FindByIdAsync(id) ?? throw new DomainException("Usuário não encontrado.");

            IList<string> roles = await userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
                throw new DomainException("O Administrador não pode ser excluído.");

            IdentityResult result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
                throw new DomainException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        private async Task<UsuarioResponseDto> ToDto(ApplicationUser user) {
            IList<string> roles = await userManager.GetRolesAsync(user);
            PerfilUsuario perfil = roles.FirstOrDefault() switch {
                "Admin" => PerfilUsuario.Admin,
                "Administrativo" => PerfilUsuario.Administrativo,
                "Master" => PerfilUsuario.Master,
                _ => PerfilUsuario.Motorista
            };

            return new UsuarioResponseDto(
                user.Id,
                user.Nome,
                user.Email!,
                user.PhoneNumber,
                perfil,
                user.Ativo
            );
        }
    }
}
