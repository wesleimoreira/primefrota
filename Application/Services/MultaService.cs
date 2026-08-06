using Application.DTOs.Multas;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services {
    public class MultaService(IMultaRepository multaRepository, IVeiculoRepository veiculoRepository, IMotoristaRepository motoristaRepository, ITenantService tenantService) : IMultaService {
        public async Task<MultaResponseDto> CreateAsync(CreateMultaDto dto) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");

            Veiculo veiculo = await veiculoRepository.GetByIdAsync(dto.VeiculoId) ?? throw new DomainException("Veículo não encontrado.");
            Motorista motorista = await motoristaRepository.GetByIdAsync(dto.MotoristaId) ?? throw new DomainException("Motorista não encontrado.");

            var multa = new Multa(empresaId, dto.VeiculoId, dto.MotoristaId, dto.DataOcorrencia, dto.Descricao, dto.Local, dto.Valor, dto.Pontos);
            await multaRepository.AddAsync(multa);

            int pontosAcumulados = await multaRepository.GetPontosAcumuladosAsync(dto.MotoristaId) + dto.Pontos;
            motorista.AtualizarPontos(pontosAcumulados);

            if (pontosAcumulados >= 20 && motorista.Status == StatusMotorista.Ativo)
                motorista.Desativar();

            motoristaRepository.Update(motorista);
            await multaRepository.SaveChangesAsync();

            return ToDto(multa, veiculo.Placa, motorista.Nome);
        }

        public async Task<MultaResponseDto?> GetByIdAsync(Guid id) {
            Multa? multa = await multaRepository.GetByIdAsync(id);
            return multa is null ? null : ToDto(multa, multa.Veiculo.Placa, multa.Motorista.Nome);
        }

        public async Task<IEnumerable<MultaResponseDto>> GetAllAsync() {
            IEnumerable<Multa> multas = await multaRepository.GetAllAsync();
            return multas.Select(m => ToDto(m, m.Veiculo.Placa, m.Motorista.Nome));
        }

        public async Task<IEnumerable<MultaResponseDto>> GetByMotoristaIdAsync(Guid motoristaId) {
            IEnumerable<Multa> multas = await multaRepository.GetByMotoristaIdAsync(motoristaId);
            return multas.Select(m => ToDto(m, m.Veiculo.Placa, m.Motorista.Nome));
        }

        public async Task<IEnumerable<MultaResponseDto>> GetByVeiculoIdAsync(Guid veiculoId) {
            IEnumerable<Multa> multas = await multaRepository.GetByVeiculoIdAsync(veiculoId);
            return multas.Select(m => ToDto(m, m.Veiculo.Placa, m.Motorista.Nome));
        }

        public async Task PagarAsync(Guid id) {
            Multa multa = await multaRepository.GetByIdAsync(id) ?? throw new DomainException("Multa não encontrada.");
            multa.Pagar();
            multaRepository.Update(multa);

            Motorista motorista = await motoristaRepository.GetByIdAsync(multa.MotoristaId) ?? throw new DomainException("Motorista não encontrado.");
            int pontosAcumulados = await multaRepository.GetPontosAcumuladosAsync(multa.MotoristaId) - multa.Pontos;
            motorista.AtualizarPontos(pontosAcumulados);
            motoristaRepository.Update(motorista);
            await multaRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id) {
            Multa multa = await multaRepository.GetByIdAsync(id) ?? throw new DomainException("Multa não encontrada.");
            DomainException.When(multa.Paga, "Não é possível excluir uma multa paga (registro histórico).");

            Guid motoristaId = multa.MotoristaId;
            multaRepository.Remove(multa);

            Motorista? motorista = await motoristaRepository.GetByIdAsync(motoristaId);
            if (motorista != null) {
                int pontosAcumulados = await multaRepository.GetPontosAcumuladosAsync(motoristaId) - multa.Pontos;
                motorista.AtualizarPontos(Math.Max(0, pontosAcumulados));
                motoristaRepository.Update(motorista);
            }

            await multaRepository.SaveChangesAsync();
        }

        private static MultaResponseDto ToDto(Multa m, string veiculoPlaca, string motoristaNome) => new(
            m.Id, m.VeiculoId, veiculoPlaca, m.MotoristaId, motoristaNome,
            m.DataOcorrencia, m.Descricao, m.Local, m.Valor, m.Pontos,
            m.Paga, m.CreatedAt, m.UpdatedAt
        );
    }
}
