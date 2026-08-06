using Application.DTOs.GPS;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services {
    public class RastreamentoService(
        IPontoGPSRepository pontoGpsRepository,
        IViagemRepository viagemRepository,
        IVeiculoRepository veiculoRepository) : IRastreamentoService {
        public async Task RegistrarPontoAsync(Guid viagemId, RegistrarPontoGPSDto dto) {
            Viagem viagem = await viagemRepository.GetByIdAsync(viagemId) ?? throw new ArgumentException("Viagem não encontrada.");

            var ponto = new PontoGPS(viagem.EmpresaId, viagemId, viagem.VeiculoId, dto.Latitude, dto.Longitude,
                dto.Velocidade, dto.Altitude, dto.Precisao, DateTime.UtcNow);

            await pontoGpsRepository.AddAsync(ponto);

            Veiculo? veiculo = await veiculoRepository.GetByIdAsync(viagem.VeiculoId);
            veiculo?.AtualizarPosicaoGps(dto.Latitude, dto.Longitude);
        }

        public async Task RegistrarPontosEmLoteAsync(Guid viagemId, IEnumerable<RegistrarPontoGPSDto> pontos) {
            Viagem viagem = await viagemRepository.GetByIdAsync(viagemId) ?? throw new ArgumentException("Viagem não encontrada.");

            var entidades = pontos.Select(dto => new PontoGPS(
                viagem.EmpresaId, viagemId, viagem.VeiculoId, dto.Latitude, dto.Longitude,
                dto.Velocidade, dto.Altitude, dto.Precisao, DateTime.UtcNow)).ToList();

            await pontoGpsRepository.AddRangeAsync(entidades);

            if (entidades.Count > 0) {
                PontoGPS ultimo = entidades.Last();
                Veiculo? veiculo = await veiculoRepository.GetByIdAsync(viagem.VeiculoId);
                veiculo?.AtualizarPosicaoGps(ultimo.Latitude, ultimo.Longitude);
            }
        }

        public async Task<RotaViagemDto?> GetRotaViagemAsync(Guid viagemId) {
            Viagem? viagem = await viagemRepository.GetByIdAsync(viagemId);
            if (viagem == null) return null;

            IEnumerable<PontoGPS> pontos = await pontoGpsRepository.GetByViagemAsync(viagemId);
            var pontosDto = pontos.Select(p => new PontoGPSDto(
                p.Latitude, p.Longitude, p.Velocidade, p.Altitude, p.Precisao, p.Timestamp)).ToList();

            return new RotaViagemDto(viagemId, viagem.Origem, viagem.Destino, viagem.DistanciaGpsKm, pontosDto);
        }

        public async Task<PosicaoVeiculoDto?> GetPosicaoVeiculoAsync(Guid veiculoId) {
            Veiculo? veiculo = await veiculoRepository.GetByIdAsync(veiculoId);
            if (veiculo?.UltimaLatitude == null || veiculo.UltimaLongitude == null) return null;

            PontoGPS? ultimoPonto = await pontoGpsRepository.GetUltimoPontoVeiculoAsync(veiculoId);

            return new PosicaoVeiculoDto(
                veiculo.Id, veiculo.Placa.ToString(), veiculo.Modelo,
                veiculo.UltimaLatitude.Value, veiculo.UltimaLongitude.Value,
                ultimoPonto?.Velocidade, veiculo.UltimaAtualizacaoGps ?? DateTime.UtcNow);
        }

        public async Task<IEnumerable<PosicaoVeiculoDto>> GetPosicoesTodosVeiculosAsync() {
            IEnumerable<Veiculo> veiculos = await veiculoRepository.GetAllAsync();
            var result = new List<PosicaoVeiculoDto>();

            foreach (Veiculo? v in veiculos.Where(v => v.UltimaLatitude.HasValue && v.UltimaLongitude.HasValue)) {
                result.Add(new PosicaoVeiculoDto(
                    v.Id, v.Placa.ToString(), v.Modelo,
                    v.UltimaLatitude!.Value, v.UltimaLongitude!.Value,
                    null, v.UltimaAtualizacaoGps ?? DateTime.UtcNow));
            }

            return result;
        }
    }
}
