using Application.DTOs.Abastecimentos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services {
    public class AbastecimentoService(IAbastecimentoRepository abastecimentoRepository, IVeiculoRepository veiculoRepository, IMotoristaRepository motoristaRepository, ITenantService tenantService) : IAbastecimentoService {
        public async Task<AbastecimentoResponseDto> CreateAsync(CreateAbastecimentoDto dto) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");

            Veiculo veiculo = await veiculoRepository.GetByIdAsync(dto.VeiculoId) ?? throw new DomainException("Veículo não encontrado.");
            Motorista motorista = await motoristaRepository.GetByIdAsync(dto.MotoristaId) ?? throw new DomainException("Motorista não encontrado.");

            DomainException.When(veiculo.Status == StatusVeiculo.Desativado, "Não é possível abastecer veículo desativado.");
            DomainException.When(veiculo.EmManutencaoAtiva, "Não é possível abastecer veículo em manutenção.");
            DomainException.When(motorista.Status == StatusMotorista.Inativo, "Não é possível abastecer com motorista inativo.");
            DomainException.When(!motorista.CNHValida, "Não é possível abastecer com motorista com CNH vencida.");
            DomainException.When(!veiculo.DocumentacaoRegular, "Veículo com documentação irregular não pode ser abastecido.");
            DomainException.When(!motorista.TemCategoriaSuficiente(veiculo.CategoriaMinimaCNH), "Motorista não possui categoria CNH suficiente para este veículo.");

            ValidarCompatibilidadeCombustivel(veiculo.Combustivel, dto.TipoCombustivel);
            DomainException.When(dto.QuilometragemAtual < veiculo.Quilometragem, "Quilometragem informada não pode ser menor que a quilometragem atual do veículo.");

            Abastecimento? ultimoAbastecimento = await abastecimentoRepository.GetUltimoAbastecimentoAsync(dto.VeiculoId);

            var abastecimento = new Abastecimento(
                empresaId, dto.VeiculoId, dto.MotoristaId, dto.Data, dto.Litros,
                dto.ValorTotal, dto.QuilometragemAtual, dto.TipoCombustivel);

            if (dto.QuilometragemAtual > veiculo.Quilometragem) {
                veiculo.AtualizarQuilometragem(dto.QuilometragemAtual);
                veiculoRepository.Update(veiculo);
            }

            await abastecimentoRepository.AddAsync(abastecimento);
            await abastecimentoRepository.SaveChangesAsync();

            decimal? consumoMedio = CalcularConsumoMedio(abastecimento, ultimoAbastecimento);
            return ToDto(abastecimento, veiculo.Placa, motorista.Nome, consumoMedio);
        }

        public async Task<AbastecimentoResponseDto?> GetByIdAsync(Guid id) {
            Abastecimento? abastecimento = await abastecimentoRepository.GetByIdAsync(id);
            if (abastecimento is null) return null;

            Veiculo? veiculo = await veiculoRepository.GetByIdAsync(abastecimento.VeiculoId);
            Motorista? motorista = await motoristaRepository.GetByIdAsync(abastecimento.MotoristaId);

            IEnumerable<Abastecimento> todos = await abastecimentoRepository.GetByVeiculoIdAsync(abastecimento.VeiculoId);
            var ordenados = todos.OrderByDescending(a => a.QuilometragemAtual).ThenByDescending(a => a.Data).ToList();
            int idx = ordenados.FindIndex(a => a.Id == abastecimento.Id);
            Abastecimento? anterior = idx < ordenados.Count - 1 ? ordenados[idx + 1] : null;
            decimal? consumoMedio = CalcularConsumoMedio(abastecimento, anterior);

            return ToDto(abastecimento, veiculo?.Placa ?? "", motorista?.Nome ?? "", consumoMedio);
        }

        public async Task<IEnumerable<AbastecimentoResponseDto>> GetAllAsync() {
            IEnumerable<Abastecimento> abastecimentos = await abastecimentoRepository.GetAllAsync();
            return abastecimentos.Select(a => ToDto(a, a.Veiculo?.Placa ?? "", a.Motorista?.Nome ?? "", null));
        }

        public async Task DeleteAsync(Guid id) {
            Abastecimento abastecimento = await abastecimentoRepository.GetByIdAsync(id) ?? throw new DomainException("Abastecimento não encontrado.");
            abastecimentoRepository.Remove(abastecimento);
            await abastecimentoRepository.SaveChangesAsync();
        }

        private static void ValidarCompatibilidadeCombustivel(TipoCombustivel veiculoCombustivel, TipoCombustivel abastecimentoCombustivel) {
            string? mensagem = veiculoCombustivel switch {
                TipoCombustivel.Eletrico => "Veículo elétrico não pode ser abastecido com combustível.",
                TipoCombustivel.Diesel when abastecimentoCombustivel != TipoCombustivel.Diesel => "Veículo diesel só aceita diesel.",
                TipoCombustivel.Gasolina when abastecimentoCombustivel != TipoCombustivel.Gasolina => "Veículo a gasolina só aceita gasolina.",
                TipoCombustivel.Alcool when abastecimentoCombustivel != TipoCombustivel.Alcool => "Veículo a álcool só aceita álcool.",
                TipoCombustivel.Flex when abastecimentoCombustivel != TipoCombustivel.Gasolina && abastecimentoCombustivel != TipoCombustivel.Alcool => "Veículo flex aceita apenas gasolina ou álcool.",
                _ => null
            };

            if (mensagem != null)
                throw new DomainException(mensagem);
        }

        private static decimal? CalcularConsumoMedio(Abastecimento atual, Abastecimento? anterior) {
            if (anterior == null) return null;
            int distancia = atual.QuilometragemAtual - anterior.QuilometragemAtual;
            if (distancia <= 0 || atual.Litros <= 0) return null;
            return Math.Round(distancia / atual.Litros, 2);
        }

        private static AbastecimentoResponseDto ToDto(Abastecimento a, string veiculoPlaca, string motoristaNome, decimal? consumoMedio) => new(
            a.Id, a.VeiculoId, veiculoPlaca, a.MotoristaId, motoristaNome,
            a.Data, a.Litros, a.ValorTotal, a.QuilometragemAtual,
            a.TipoCombustivel, a.PrecoPorLitro, consumoMedio, a.CreatedAt
        );
    }
}
