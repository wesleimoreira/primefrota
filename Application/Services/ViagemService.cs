using Application.DTOs.Viagens;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services {
    public class ViagemService(IViagemRepository viagemRepository, IVeiculoRepository veiculoRepository, IMotoristaRepository motoristaRepository, ITenantService tenantService) : IViagemService {
        public async Task<ViagemResponseDto> CreateAsync(CreateViagemDto dto) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");

            Veiculo veiculo = await veiculoRepository.GetByIdAsync(dto.VeiculoId) ?? throw new DomainException("Veículo não encontrado.");
            Motorista motorista = await motoristaRepository.GetByIdAsync(dto.MotoristaId) ?? throw new DomainException("Motorista não encontrado.");

            DomainException.When(veiculo.Status != StatusVeiculo.Ativo, "Veículo não está ativo.");
            DomainException.When(motorista.Status != StatusMotorista.Ativo, "Motorista não está ativo.");
            DomainException.When(!motorista.CNHValida, "Motorista com CNH vencida.");
            DomainException.When(!motorista.TemCategoriaSuficiente(veiculo.CategoriaMinimaCNH), "Motorista não possui categoria CNH suficiente para este veículo.");
            DomainException.When(!veiculo.DocumentacaoRegular, "Veículo com documentação irregular.");

            bool temViagemAtiva = await viagemRepository.VeiculoTemViagemAtivaAsync(dto.VeiculoId);
            DomainException.When(temViagemAtiva, "Veículo já possui uma viagem em andamento.");
            DomainException.When(dto.KmSaida < veiculo.Quilometragem, "Quilometragem de saída não pode ser menor que a quilometragem atual do veículo.");

            var viagem = new Viagem(empresaId, dto.VeiculoId, dto.MotoristaId, dto.Origem, dto.Destino, dto.DataSaida, dto.KmSaida, dto.Observacoes);

            await viagemRepository.AddAsync(viagem);
            await viagemRepository.SaveChangesAsync();

            return ToDto(viagem, veiculo.Placa, motorista.Nome);
        }

        public async Task<ViagemResponseDto?> GetByIdAsync(Guid id) {
            Viagem? viagem = await viagemRepository.GetByIdAsync(id);
            return viagem is null ? null : ToDto(viagem, viagem.Veiculo.Placa, viagem.Motorista?.Nome ?? "");
        }

        public async Task<IEnumerable<ViagemResponseDto>> GetAllAsync() {
            IEnumerable<Viagem> viagens = await viagemRepository.GetAllAsync();
            return viagens.Select(v => ToDto(v, v.Veiculo.Placa, v.Motorista?.Nome ?? ""));
        }

        public async Task FinalizarAsync(Guid id, FinalizarViagemDto dto) {
            Viagem viagem = await viagemRepository.GetByIdAsync(id) ?? throw new DomainException("Viagem não encontrada.");
            viagem.Finalizar(dto.DataChegada, dto.KmChegada);

            Veiculo? veiculo = await veiculoRepository.GetByIdAsync(viagem.VeiculoId);
            if (veiculo is not null && dto.KmChegada > veiculo.Quilometragem) {
                veiculo.AtualizarQuilometragem(dto.KmChegada);
                veiculoRepository.Update(veiculo);
            }

            viagemRepository.Update(viagem);
            await viagemRepository.SaveChangesAsync();
        }

        public async Task CancelarAsync(Guid id) {
            Viagem viagem = await viagemRepository.GetByIdAsync(id) ?? throw new DomainException("Viagem não encontrada.");
            viagem.Cancelar();
            viagemRepository.Update(viagem);
            await viagemRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id) {
            Viagem viagem = await viagemRepository.GetByIdAsync(id) ?? throw new DomainException("Viagem não encontrada.");
            viagemRepository.Remove(viagem);
            await viagemRepository.SaveChangesAsync();
        }

        private static ViagemResponseDto ToDto(Viagem v, string veiculoPlaca, string motoristaNome) => new(
            v.Id, v.VeiculoId, veiculoPlaca, v.MotoristaId, motoristaNome,
            v.Origem, v.Destino, v.DataSaida, v.DataChegada,
            v.KmSaida, v.KmChegada, v.Observacoes, v.Status,
            v.DistanciaPercorrida, v.CreatedAt, v.UpdatedAt
        );
    }
}
