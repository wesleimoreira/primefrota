using Application.DTOs.Pneus;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services {
    public class PneuService(IPneuRepository pneuRepository, IVeiculoRepository veiculoRepository, ITenantService tenantService) : IPneuService {
        public async Task<PneuResponseDto> CreateAsync(CreatePneuDto dto) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");
            var pneu = new Pneu(empresaId, dto.Marca, dto.Modelo, dto.VidaUtilKm);

            await pneuRepository.AddAsync(pneu);
            await pneuRepository.SaveChangesAsync();

            return ToDto(pneu, null, 0);
        }

        public async Task<PneuResponseDto?> GetByIdAsync(Guid id) {
            Pneu? pneu = await pneuRepository.GetByIdAsync(id);

            if (pneu is null) {
                return null;
            }

            int kmAtual = pneu.Veiculo?.Quilometragem ?? 0;
            return ToDto(pneu, pneu.Veiculo is not null ? (string)pneu.Veiculo.Placa : null, kmAtual);
        }

        public async Task<IEnumerable<PneuResponseDto>> GetAllAsync() {
            IEnumerable<Pneu> pneus = await pneuRepository.GetAllAsync();
            return pneus.Select(p => ToDto(p,
                p.Veiculo is not null ? (string)p.Veiculo.Placa : null,
                p.Veiculo?.Quilometragem ?? 0));
        }

        public async Task<IEnumerable<PneuResponseDto>> GetByVeiculoIdAsync(Guid veiculoId) {
            Veiculo veiculo = await veiculoRepository.GetByIdAsync(veiculoId) ?? throw new DomainException("Veículo não encontrado.");

            IEnumerable<Pneu> pneus = await pneuRepository.GetByVeiculoIdAsync(veiculoId);
            return pneus.Select(p => ToDto(p, (string)veiculo.Placa, veiculo.Quilometragem));
        }

        public async Task<IEnumerable<PneuResponseDto>> GetEmEstoqueAsync() {
            IEnumerable<Pneu> pneus = await pneuRepository.GetEmEstoqueAsync();
            return pneus.Select(p => ToDto(p, null, 0));
        }

        public async Task InstalarAsync(Guid id, InstalarPneuDto dto) {
            Pneu pneu = await pneuRepository.GetByIdAsync(id) ?? throw new DomainException("Pneu não encontrado.");

            Veiculo veiculo = await veiculoRepository.GetByIdAsync(dto.VeiculoId) ?? throw new DomainException("Veículo não encontrado.");

            IEnumerable<Pneu> pneusNoVeiculo = await pneuRepository.GetByVeiculoIdAsync(dto.VeiculoId);
            bool posicaoOcupada = pneusNoVeiculo.Any(p => p.Id != id &&
                string.Equals(p.Posicao, dto.Posicao, StringComparison.OrdinalIgnoreCase));
            DomainException.When(posicaoOcupada, $"Posição '{dto.Posicao}' já está ocupada neste veículo.");

            pneu.Instalar(dto.VeiculoId, dto.Posicao, veiculo.Quilometragem);

            pneuRepository.Update(pneu);
            await pneuRepository.SaveChangesAsync();
        }

        public async Task RemoverAsync(Guid id) {
            Pneu pneu = await pneuRepository.GetByIdAsync(id) ?? throw new DomainException("Pneu não encontrado.");

            pneu.Remover();

            pneuRepository.Update(pneu);
            await pneuRepository.SaveChangesAsync();
        }

        public async Task DescartarAsync(Guid id) {
            Pneu pneu = await pneuRepository.GetByIdAsync(id) ?? throw new DomainException("Pneu não encontrado.");

            pneu.Descartar();

            pneuRepository.Update(pneu);
            await pneuRepository.SaveChangesAsync();
        }

        public async Task RodizioAsync(Guid veiculoId, RodizioPneuDto dto) {
            _ = await veiculoRepository.GetByIdAsync(veiculoId) ?? throw new DomainException("Veículo não encontrado.");

            var pneusDoVeiculo = (await pneuRepository.GetByVeiculoIdAsync(veiculoId)).ToDictionary(p => p.Id);

            foreach (RodizioItemDto item in dto.Itens) {
                if (!pneusDoVeiculo.TryGetValue(item.PneuId, out var pneu)) {
                    throw new DomainException($"Pneu {item.PneuId} não encontrado ou não pertence ao veículo informado.");
                }

                pneu.AlterarPosicao(item.NovaPosicao);
                pneuRepository.Update(pneu);
            }

            await pneuRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id) {
            Pneu pneu = await pneuRepository.GetByIdAsync(id) ?? throw new DomainException("Pneu não encontrado.");

            pneuRepository.Remove(pneu);
            await pneuRepository.SaveChangesAsync();
        }

        private static PneuResponseDto ToDto(Pneu p, string? veiculoPlaca, int kmAtual) => new(
            p.Id, p.VeiculoId, veiculoPlaca, p.Posicao,
            p.Marca, p.Modelo, p.DataInstalacao, p.KmInstalacao,
            p.VidaUtilKm, p.Status,
            p.PercentualVidaUtil(kmAtual), p.AlertaDesgaste(kmAtual),
            p.CreatedAt, p.UpdatedAt
        );
    }
}
