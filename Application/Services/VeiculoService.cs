using Application.DTOs.Veiculos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using Domain.Plans;

namespace Application.Services {
    public class VeiculoService(IVeiculoRepository repository, IManutencaoRepository manutencaoRepository, ITenantService tenantService, IFrotaQueryRepository query) : IVeiculoService {
        public async Task<VeiculoResponseDto> CreateAsync(CreateVeiculoDto dto) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");

            (Domain.Enums.TipoPlano plano, int totalVeiculos, _, _) = await query.GetContadoresLimiteAsync();
            (int Veiculos, _, _) = PlanLimits.Get(plano);
            DomainException.When(
                totalVeiculos >= Veiculos,
                $"Limite atingido: o plano {plano} permite até {Veiculos} veículo(s). " +
                "Para adicionar mais veículos, faça upgrade do plano.");

            Veiculo? existente = await repository.GetByPlacaAsync(dto.Placa);
            DomainException.When(existente != null, "Já existe um veículo com esta placa.");

            var veiculo = new Veiculo(empresaId, dto.Marca, dto.Modelo, dto.AnoFabricacao, dto.Placa, dto.Combustivel, dto.CategoriaMinimaCNH, dto.Quilometragem);

            if (dto.VencimentoIPVA.HasValue || dto.VencimentoLicenciamento.HasValue || dto.VencimentoSeguro.HasValue) {
                veiculo.AtualizarDocumentos(dto.VencimentoIPVA, dto.VencimentoLicenciamento, dto.VencimentoSeguro);
            }

            await repository.AddAsync(veiculo);
            await repository.SaveChangesAsync();

            return ToDto(veiculo);
        }

        public async Task<VeiculoResponseDto?> GetByIdAsync(Guid id) {
            Veiculo? veiculo = await repository.GetByIdAsync(id);
            return veiculo is null ? null : ToDto(veiculo);
        }

        public async Task<IEnumerable<VeiculoResponseDto>> GetAllAsync() {
            IEnumerable<Veiculo> veiculos = await repository.GetAllAsync();
            return veiculos.Select(ToDto);
        }

        public async Task UpdateAsync(Guid id, UpdateVeiculoDto dto) {
            Veiculo veiculo = await repository.GetByIdAsync(id) ?? throw new DomainException("Veículo não encontrado.");

            veiculo.Atualizar(dto.Marca, dto.Modelo, dto.AnoFabricacao, dto.Combustivel, dto.CategoriaMinimaCNH, dto.Quilometragem);
            veiculo.AtualizarDocumentos(dto.VencimentoIPVA, dto.VencimentoLicenciamento, dto.VencimentoSeguro);
            repository.Update(veiculo);
            await repository.SaveChangesAsync();
        }

        public async Task DesativarAsync(Guid id) {
            Veiculo veiculo = await repository.GetByIdAsync(id) ?? throw new DomainException("Veículo não encontrado.");

            bool temManutencaoAtiva = await manutencaoRepository.VeiculoTemManutencaoAtiva(id);
            DomainException.When(temManutencaoAtiva, "Não é possível desativar veículo com manutenção em andamento.");

            bool temAbastecimentoRecente = await repository.HasAbastecimentosRecentes(id, 30);
            DomainException.When(temAbastecimentoRecente, "Não é possível desativar veículo com abastecimentos nos últimos 30 dias.");

            veiculo.Desativar();
            repository.Update(veiculo);
            await repository.SaveChangesAsync();
        }

        public async Task AtualizarDocumentosAsync(Guid id, DateTime? vencimentoIpva, DateTime? vencimentoLicenciamento, DateTime? vencimentoSeguro) {
            Veiculo veiculo = await repository.GetByIdAsync(id) ?? throw new DomainException("Veículo não encontrado.");

            veiculo.AtualizarDocumentos(vencimentoIpva, vencimentoLicenciamento, vencimentoSeguro);
            repository.Update(veiculo);
            await repository.SaveChangesAsync();
        }

        private static VeiculoResponseDto ToDto(Veiculo v) => new(
            v.Id, v.Marca, v.Modelo, v.AnoFabricacao, v.Quilometragem,
            v.Placa, v.Combustivel, v.Status, v.CategoriaMinimaCNH,
            v.VencimentoIPVA, v.VencimentoLicenciamento, v.VencimentoSeguro,
            v.DocumentacaoRegular, v.DocumentosProximosVencimento,
            v.CreatedAt, v.UpdatedAt
        );
    }
}
