using Application.DTOs.Motoristas;
using Application.DTOs.Usuarios;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Domain.Plans;

namespace Application.Services {
    public class MotoristaService(IMotoristaRepository repository, ITenantService tenantService, IFrotaQueryRepository query, IUsuarioService usuarioService) : IMotoristaService {
        public async Task<MotoristaResponseDto> CreateAsync(CreateMotoristaDto dto) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");

            (TipoPlano plano, _, _, int totalMotoristas) = await query.GetContadoresLimiteAsync();
            (_, _, int Motoristas) = PlanLimits.Get(plano);
            DomainException.When(
                totalMotoristas >= Motoristas,
                $"Limite atingido: o plano {plano} permite até {Motoristas} motorista(s). " +
                "Para adicionar mais motoristas, faça upgrade do plano.");

            Motorista? existenteCnh = await repository.GetByCNHAsync(dto.CNH);
            DomainException.When(existenteCnh != null, "Já existe um motorista com esta CNH.");

            Motorista? existenteEmail = await repository.GetByEmailAsync(dto.Email);
            DomainException.When(existenteEmail != null, "Já existe um motorista com este email.");

            var motorista = new Motorista(empresaId, dto.Nome, dto.CNH, dto.Telefone, dto.Email, dto.ValidadeCNH, dto.CategoriaCNH);
            await repository.AddAsync(motorista);
            await repository.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(dto.Senha)) {
                var usuarioDto = new CreateUsuarioDto(
                    dto.Nome,
                    dto.Email,
                    dto.Telefone,
                    dto.Senha,
                    PerfilUsuario.Motorista,
                    motorista.Id);
                await usuarioService.CreateAsync(usuarioDto);
            }

            return ToDto(motorista);
        }

        public async Task<MotoristaResponseDto?> GetByIdAsync(Guid id) {
            Motorista? motorista = await repository.GetByIdAsync(id);
            return motorista is null ? null : ToDto(motorista);
        }

        public async Task<IEnumerable<MotoristaResponseDto>> GetAllAsync() {
            IEnumerable<Motorista> motoristas = await repository.GetAllAsync();
            return motoristas.Select(ToDto);
        }

        public async Task UpdateAsync(Guid id, UpdateMotoristaDto dto) {
            Motorista motorista = await repository.GetByIdAsync(id) ?? throw new DomainException("Motorista não encontrado.");

            Motorista? existenteEmail = await repository.GetByEmailAsync(dto.Email);
            DomainException.When(existenteEmail != null && existenteEmail.Id != id, "Já existe um motorista com este email.");

            motorista.Atualizar(dto.Nome, dto.Telefone, dto.Email, dto.ValidadeCNH, dto.CategoriaCNH);
            repository.Update(motorista);
            await repository.SaveChangesAsync();
        }

        public async Task DesativarAsync(Guid id) {
            Motorista motorista = await repository.GetByIdAsync(id) ?? throw new DomainException("Motorista não encontrado.");

            motorista.Desativar();
            repository.Update(motorista);
            await repository.SaveChangesAsync();
        }

        private static MotoristaResponseDto ToDto(Motorista m) => new(
            m.Id, m.Nome, m.CNH, m.Telefone, m.Email, m.Status,
            m.ValidadeCNH, m.CNHValida, m.CategoriaCNH, m.PontosAcumulados,
            m.CreatedAt, m.UpdatedAt
        );
    }
}
