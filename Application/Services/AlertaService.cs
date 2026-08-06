using Application.DTOs.Alertas;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services {
    public class AlertaService(IAlertaRepository alertaRepository) : IAlertaService {
        public async Task<IEnumerable<AlertaResponseDto>> GetPendentesAsync() {
            IEnumerable<Alerta> alertas = await alertaRepository.GetPendentesAsync();
            return alertas.Select(ToDto);
        }

        public async Task<IEnumerable<AlertaResponseDto>> GetAllAsync() {
            IEnumerable<Alerta> alertas = await alertaRepository.GetAllAsync();
            return alertas.Select(ToDto);
        }

        public async Task<IEnumerable<AlertaResponseDto>> GetByVeiculoIdAsync(Guid veiculoId) {
            IEnumerable<Alerta> alertas = await alertaRepository.GetByVeiculoIdAsync(veiculoId);
            return alertas.Select(ToDto);
        }

        public async Task<IEnumerable<AlertaResponseDto>> GetByMotoristaIdAsync(Guid motoristaId) {
            IEnumerable<Alerta> alertas = await alertaRepository.GetByMotoristaIdAsync(motoristaId);
            return alertas.Select(ToDto);
        }

        public async Task MarcarComoLidoAsync(Guid id) {
            Alerta alerta = await alertaRepository.GetByIdAsync(id) ?? throw new DomainException("Alerta não encontrado.");

            alerta.MarcarComoLido();
            alertaRepository.Update(alerta);
            await alertaRepository.SaveChangesAsync();
        }

        public async Task MarcarTodosComoLidosAsync() {
            IEnumerable<Alerta> pendentes = await alertaRepository.GetPendentesAsync();
            foreach (Alerta alerta in pendentes) {
                alerta.MarcarComoLido();
                alertaRepository.Update(alerta);
            }

            await alertaRepository.SaveChangesAsync();
        }

        private static AlertaResponseDto ToDto(Alerta a) => new(
            a.Id, a.VeiculoId, a.MotoristaId,
            a.Tipo.ToString(), a.Gravidade.ToString(),
            a.Mensagem, a.Lido, a.NotificadoEm,
            a.CreatedAt, a.UpdatedAt
        );
    }
}
