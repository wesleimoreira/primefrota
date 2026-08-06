using Application.DTOs.Manutencoes;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services {
    public class ManutencaoService(IManutencaoRepository manutencaoRepository, IVeiculoRepository veiculoRepository, ITenantService tenantService) : IManutencaoService {
        public async Task<ManutencaoResponseDto> CreateAsync(CreateManutencaoDto dto) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");

            Veiculo veiculo = await veiculoRepository.GetByIdAsync(dto.VeiculoId) ?? throw new DomainException("Veículo não encontrado.");
            DomainException.When(veiculo.Status == StatusVeiculo.Desativado, "Não é possível criar manutenção para veículo desativado.");

            bool temManutencaoAtiva = await manutencaoRepository.VeiculoTemManutencaoAtiva(dto.VeiculoId);
            DomainException.When(temManutencaoAtiva, "Este veículo já possui uma manutenção em andamento.");

            veiculo.EnviarParaManutencao();
            veiculoRepository.Update(veiculo);

            var manutencao = new Manutencao(empresaId, dto.VeiculoId, dto.Descricao, dto.DataEntrada, dto.CustoEstimado, dto.Tipo);
            await manutencaoRepository.AddAsync(manutencao);
            await manutencaoRepository.SaveChangesAsync();

            return ToDto(manutencao, veiculo.Placa);
        }

        public async Task<ManutencaoResponseDto?> GetByIdAsync(Guid id) {
            Manutencao? manutencao = await manutencaoRepository.GetByIdAsync(id);
            if (manutencao is null) return null;

            Veiculo? veiculo = await veiculoRepository.GetByIdAsync(manutencao.VeiculoId);
            return ToDto(manutencao, veiculo?.Placa ?? "");
        }

        public async Task<IEnumerable<ManutencaoResponseDto>> GetAllAsync() {
            IEnumerable<Manutencao> manutencoes = await manutencaoRepository.GetAllAsync();
            return manutencoes.Select(m => ToDto(m, m.Veiculo?.Placa ?? ""));
        }

        public async Task FinalizarAsync(Guid id, DateTime dataSaida, decimal custoFinal) {
            Manutencao manutencao = await manutencaoRepository.GetByIdAsync(id) ?? throw new DomainException("Manutenção não encontrada.");
            manutencao.Finalizar(dataSaida, custoFinal);

            Veiculo veiculo = await veiculoRepository.GetByIdAsync(manutencao.VeiculoId) ?? throw new DomainException("Veículo não encontrado.");
            veiculo.LiberarDaManutencao();
            veiculoRepository.Update(veiculo);
            manutencaoRepository.Update(manutencao);
            await manutencaoRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id) {
            Manutencao manutencao = await manutencaoRepository.GetByIdAsync(id) ?? throw new DomainException("Manutenção não encontrada.");
            DomainException.When(manutencao.Finalizada, "Não é possível excluir uma manutenção finalizada (registro histórico).");

            Veiculo? veiculo = await veiculoRepository.GetByIdAsync(manutencao.VeiculoId);
            if (veiculo != null) {
                veiculo.LiberarDaManutencao();
                veiculoRepository.Update(veiculo);
            }

            manutencaoRepository.Remove(manutencao);
            await manutencaoRepository.SaveChangesAsync();
        }

        private static ManutencaoResponseDto ToDto(Manutencao m, string veiculoPlaca) => new(
            m.Id, m.VeiculoId, veiculoPlaca, m.Descricao, m.DataEntrada,
            m.DataSaida, m.CustoEstimado, m.CustoFinal, m.Finalizada, m.Tipo, m.CreatedAt, m.UpdatedAt
        );
    }
}
