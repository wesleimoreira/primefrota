using Application.DTOs.Agendamentos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services {
    public class AgendamentoManutencaoService(IAgendamentoManutencaoRepository agendamentoRepository, IVeiculoRepository veiculoRepository, ITenantService tenantService) : IAgendamentoManutencaoService {
        public async Task<AgendamentoResponseDto> CreateAsync(CreateAgendamentoDto dto) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");
            Veiculo veiculo = await veiculoRepository.GetByIdAsync(dto.VeiculoId) ?? throw new DomainException("Veículo não encontrado.");

            var agendamento = new AgendamentoManutencao(empresaId, dto.VeiculoId, dto.Descricao, dto.TipoManutencao, dto.IntervaloKm, dto.IntervaloDias);

            await agendamentoRepository.AddAsync(agendamento);
            await agendamentoRepository.SaveChangesAsync();

            return ToDto(agendamento, veiculo.Placa, veiculo.Quilometragem);
        }

        public async Task<AgendamentoResponseDto?> GetByIdAsync(Guid id) {
            AgendamentoManutencao? agendamento = await agendamentoRepository.GetByIdAsync(id);

            if (agendamento is null) {
                return null;
            }

            int kmAtual = agendamento.Veiculo?.Quilometragem ?? 0;
            return ToDto(agendamento, agendamento.Veiculo?.Placa ?? "", kmAtual);
        }

        public async Task<IEnumerable<AgendamentoResponseDto>> GetAllAsync() {
            IEnumerable<AgendamentoManutencao> agendamentos = await agendamentoRepository.GetAllAsync();
            return agendamentos.Select(a => ToDto(a, a.Veiculo.Placa, a.Veiculo?.Quilometragem ?? 0));
        }

        public async Task<IEnumerable<AgendamentoResponseDto>> GetVencidosAsync() {
            IEnumerable<AgendamentoManutencao> ativos = await agendamentoRepository.GetAtivosAsync();
            var vencidos = new List<AgendamentoResponseDto>();

            foreach (AgendamentoManutencao a in ativos) {
                int kmAtual = a.Veiculo?.Quilometragem ?? 0;

                if (a.EstaVencido(kmAtual)) {
                    vencidos.Add(ToDto(a, a.Veiculo?.Placa ?? "", kmAtual));
                }
            }

            return vencidos;
        }

        public async Task UpdateAsync(Guid id, UpdateAgendamentoDto dto) {
            AgendamentoManutencao agendamento = await agendamentoRepository.GetByIdAsync(id) ?? throw new DomainException("Agendamento não encontrado.");

            agendamento.Atualizar(dto.Descricao, dto.IntervaloKm, dto.IntervaloDias);

            agendamentoRepository.Update(agendamento);
            await agendamentoRepository.SaveChangesAsync();
        }

        public async Task AtivarAsync(Guid id) {
            AgendamentoManutencao agendamento = await agendamentoRepository.GetByIdAsync(id) ?? throw new DomainException("Agendamento não encontrado.");

            agendamento.Ativar();

            agendamentoRepository.Update(agendamento);
            await agendamentoRepository.SaveChangesAsync();
        }

        public async Task DesativarAsync(Guid id) {
            AgendamentoManutencao agendamento = await agendamentoRepository.GetByIdAsync(id) ?? throw new DomainException("Agendamento não encontrado.");

            agendamento.Desativar();

            agendamentoRepository.Update(agendamento);
            await agendamentoRepository.SaveChangesAsync();
        }

        public async Task RegistrarExecucaoAsync(Guid id, RegistrarExecucaoDto dto) {
            AgendamentoManutencao agendamento = await agendamentoRepository.GetByIdAsync(id) ?? throw new DomainException("Agendamento não encontrado.");

            agendamento.RegistrarExecucao(dto.Km, dto.Data);

            agendamentoRepository.Update(agendamento);
            await agendamentoRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id) {
            AgendamentoManutencao agendamento = await agendamentoRepository.GetByIdAsync(id) ?? throw new DomainException("Agendamento não encontrado.");

            agendamentoRepository.Remove(agendamento);
            await agendamentoRepository.SaveChangesAsync();
        }

        private static AgendamentoResponseDto ToDto(AgendamentoManutencao a, string veiculoPlaca, int kmAtual) => new(
            a.Id, a.VeiculoId, veiculoPlaca, a.Descricao, a.TipoManutencao,
            a.IntervaloKm, a.IntervaloDias,
            a.UltimaExecucaoKm, a.UltimaExecucaoData,
            a.Ativo, a.ProximaExecucaoKm, a.ProximaExecucaoData,
            a.EstaVencido(kmAtual),
            a.CreatedAt, a.UpdatedAt
        );
    }
}
