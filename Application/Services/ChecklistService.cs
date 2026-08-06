using Application.DTOs.Checklists;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services {
    public class ChecklistService(IChecklistRepository checklistRepository, IVeiculoRepository veiculoRepository, IMotoristaRepository motoristaRepository, IViagemRepository viagemRepository, ITenantService tenantService) : IChecklistService {
        public async Task<ChecklistResponseDto> CreateAsync(CreateChecklistDto dto) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");
            Veiculo veiculo = await veiculoRepository.GetByIdAsync(dto.VeiculoId) ?? throw new DomainException("Veículo não encontrado.");

            Motorista motorista = await motoristaRepository.GetByIdAsync(dto.MotoristaId) ?? throw new DomainException("Motorista não encontrado.");

            if (dto.ViagemId.HasValue) {
                _ = await viagemRepository.GetByIdAsync(dto.ViagemId.Value) ?? throw new DomainException("Viagem não encontrada.");
            }

            var checklist = new Checklist(empresaId, dto.VeiculoId, dto.MotoristaId, dto.ViagemId, dto.Tipo, dto.DataInspecao, dto.Observacoes);

            foreach (CreateChecklistRespostaDto respostaDto in dto.Respostas) {
                checklist.AdicionarResposta(new ChecklistResposta(respostaDto.Descricao, respostaDto.Conforme, respostaDto.Observacao));
            }

            await checklistRepository.AddAsync(checklist);
            await checklistRepository.SaveChangesAsync();

            return ToDto(checklist, veiculo.Placa, motorista.Nome);
        }

        public async Task<ChecklistResponseDto?> GetByIdAsync(Guid id) {
            Checklist? checklist = await checklistRepository.GetByIdAsync(id);
            return checklist is null ? null : ToDto(checklist, checklist.Veiculo.Placa, checklist.Motorista?.Nome ?? "");
        }

        public async Task<IEnumerable<ChecklistResponseDto>> GetAllAsync() {
            IEnumerable<Checklist> checklists = await checklistRepository.GetAllAsync();
            return checklists.Select(c => ToDto(c, c.Veiculo.Placa, c.Motorista?.Nome ?? ""));
        }

        public async Task<IEnumerable<ChecklistResponseDto>> GetByVeiculoIdAsync(Guid veiculoId) {
            IEnumerable<Checklist> checklists = await checklistRepository.GetByVeiculoIdAsync(veiculoId);
            return checklists.Select(c => ToDto(c, c.Veiculo.Placa, c.Motorista?.Nome ?? ""));
        }

        public async Task<IEnumerable<ChecklistResponseDto>> GetByViagemIdAsync(Guid viagemId) {
            IEnumerable<Checklist> checklists = await checklistRepository.GetByViagemIdAsync(viagemId);
            return checklists.Select(c => ToDto(c, c.Veiculo.Placa, c.Motorista?.Nome ?? ""));
        }

        public async Task<ChecklistResponseDto> MarcarRespostaAsync(Guid checklistId, Guid respostaId, bool conforme) {
            Checklist checklist = await checklistRepository.GetByIdAsync(checklistId) ?? throw new DomainException("Checklist não encontrado.");
            checklist.AtualizarResposta(respostaId, conforme);
            await checklistRepository.SaveChangesAsync();
            return ToDto(checklist, checklist.Veiculo.Placa, checklist.Motorista?.Nome ?? "");
        }

        public async Task<ChecklistResponseDto> FinalizarAsync(Guid id) {
            Checklist checklist = await checklistRepository.GetByIdAsync(id) ?? throw new DomainException("Checklist não encontrado.");
            checklist.Finalizar();
            await checklistRepository.SaveChangesAsync();
            return ToDto(checklist, checklist.Veiculo.Placa, checklist.Motorista?.Nome ?? "");
        }

        public async Task DeleteAsync(Guid id) {
            Checklist checklist = await checklistRepository.GetByIdAsync(id) ?? throw new DomainException("Checklist não encontrado.");
            checklistRepository.Remove(checklist);
            await checklistRepository.SaveChangesAsync();
        }

        private static ChecklistResponseDto ToDto(Checklist c, string veiculoPlaca, string motoristaNome) => new(
            c.Id, c.VeiculoId, veiculoPlaca, c.MotoristaId, motoristaNome,
            c.ViagemId, c.Tipo, c.Status, c.DataInspecao, c.Observacoes,
            c.TodosConformes, c.TotalItens, c.ItensConformes,
            c.Respostas.Select(r => new ChecklistRespostaResponseDto(r.Id, r.Descricao, r.Conforme, r.Observacao)).ToList(),
            c.CreatedAt, c.UpdatedAt
        );
    }
}
