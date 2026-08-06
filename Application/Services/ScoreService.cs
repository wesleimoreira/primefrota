using Application.DTOs.Score;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services {
    public class ScoreService(IPontuacaoViagemRepository pontuacaoRepository, IPontoGPSRepository pontoGpsRepository, IViagemRepository viagemRepository, IMotoristaRepository motoristaRepository) : IScoreService {
        public async Task<PontuacaoViagemDto?> CalcularScoreViagemAsync(Guid viagemId) {
            Viagem? viagem = await viagemRepository.GetByIdAsync(viagemId);
            if (viagem == null) return null;

            PontuacaoViagem? existente = await pontuacaoRepository.GetByViagemAsync(viagemId);
            if (existente != null) {
                return MapToDto(existente, viagem.DataSaida);
            }

            var pontos = (await pontoGpsRepository.GetByViagemAsync(viagemId)).ToList();

            double pontosVelocidade = CalcularPontosVelocidade(pontos);
            double pontosFreadas = CalcularPontosFreadas(pontos);
            double pontosAceleracoes = CalcularPontosAceleracoes(pontos);
            double pontosRota = CalcularPontosRota(pontos, viagem);

            var pontuacao = new PontuacaoViagem(viagem.EmpresaId, viagemId, viagem.MotoristaId, pontosVelocidade, pontosFreadas, pontosAceleracoes, pontosRota);

            await pontuacaoRepository.AddAsync(pontuacao);
            return MapToDto(pontuacao, viagem.DataSaida);
        }

        public async Task<ScoreMotoristaDto?> GetScoreMotoristaAsync(Guid motoristaId) {
            Motorista? motorista = await motoristaRepository.GetByIdAsync(motoristaId);
            if (motorista == null) return null;

            var pontuacoes = (await pontuacaoRepository.GetByMotoristaAsync(motoristaId)).ToList();
            if (pontuacoes.Count == 0) {
                return new ScoreMotoristaDto(motoristaId, motorista.Nome, 0, 0, 0, 0, []);
            }

            var viagens = new Dictionary<Guid, DateTime>();
            foreach (PontuacaoViagem? p in pontuacoes) {
                Viagem? v = await viagemRepository.GetByIdAsync(p.ViagemId);
                if (v != null) viagens[p.ViagemId] = v.DataSaida;
            }

            var historico = pontuacoes
                .Select(p => MapToDto(p, viagens.GetValueOrDefault(p.ViagemId)))
                .OrderByDescending(h => h.DataViagem).ToList();

            return new ScoreMotoristaDto(
                motoristaId, motorista.Nome,
                Math.Round(pontuacoes.Average(p => p.PontuacaoFinal), 1),
                pontuacoes.Count,
                pontuacoes.Max(p => p.PontuacaoFinal),
                pontuacoes.Min(p => p.PontuacaoFinal),
                historico);
        }

        public async Task<List<RankingMotoristaDto>> GetRankingAsync() {
            var todas = (await pontuacaoRepository.GetAllAsync()).ToList();
            IEnumerable<Motorista> motoristas = await motoristaRepository.GetAllAsync();

            var grupos = todas.GroupBy(p => p.MotoristaId)
                .Select(g => {
                    Motorista? motorista = motoristas.FirstOrDefault(m => m.Id == g.Key);
                    return new {
                        MotoristaId = g.Key,
                        Nome = motorista?.Nome ?? "Desconhecido",
                        ScoreMedio = Math.Round(g.Average(p => p.PontuacaoFinal), 1),
                        TotalViagens = g.Count()
                    };
                })
                .OrderByDescending(x => x.ScoreMedio)
                .ToList();

            return [.. grupos.Select((g, i) => new RankingMotoristaDto(i + 1, g.MotoristaId, g.Nome, g.ScoreMedio, g.TotalViagens))];
        }

        private static double CalcularPontosVelocidade(List<PontoGPS> pontos) {
            if (pontos.Count == 0) return 100;

            var pontosComVelocidade = pontos.Where(p => p.Velocidade.HasValue).ToList();
            if (pontosComVelocidade.Count == 0) return 100;

            // Penalize for high speed (>120 km/h severe, >100 moderate)
            int excessos = pontosComVelocidade.Count(p => p.Velocidade > 120);
            int moderados = pontosComVelocidade.Count(p => p.Velocidade > 100 && p.Velocidade <= 120);

            double penalidade = (excessos * 5.0 + moderados * 2.0) / pontosComVelocidade.Count * 100;
            return Math.Max(0, Math.Round(100 - penalidade, 1));
        }

        private static double CalcularPontosFreadas(List<PontoGPS> pontos) {
            if (pontos.Count < 2) return 100;

            int freadasBruscas = 0;
            for (int i = 1; i < pontos.Count; i++) {
                if (pontos[i].Velocidade.HasValue && pontos[i - 1].Velocidade.HasValue) {
                    double deltaV = pontos[i].Velocidade!.Value - pontos[i - 1].Velocidade!.Value;
                    double deltaT = (pontos[i].Timestamp - pontos[i - 1].Timestamp).TotalSeconds;
                    if (deltaT > 0 && deltaV / deltaT < -3.0) // deceleration > 3 m/s²
                        freadasBruscas++;
                }
            }

            double penalidade = freadasBruscas * 10.0;
            return Math.Max(0, Math.Round(100 - penalidade, 1));
        }

        private static double CalcularPontosAceleracoes(List<PontoGPS> pontos) {
            if (pontos.Count < 2) return 100;

            int aceleracoesBruscas = 0;
            for (int i = 1; i < pontos.Count; i++) {
                if (pontos[i].Velocidade.HasValue && pontos[i - 1].Velocidade.HasValue) {
                    double deltaV = pontos[i].Velocidade!.Value - pontos[i - 1].Velocidade!.Value;
                    double deltaT = (pontos[i].Timestamp - pontos[i - 1].Timestamp).TotalSeconds;
                    if (deltaT > 0 && deltaV / deltaT > 3.0) // acceleration > 3 m/s²
                        aceleracoesBruscas++;
                }
            }

            double penalidade = aceleracoesBruscas * 10.0;
            return Math.Max(0, Math.Round(100 - penalidade, 1));
        }

        private static double CalcularPontosRota(List<PontoGPS> pontos, Viagem viagem) {
            // If no coordinates for origin/destination, give full score
            if (!viagem.OrigemLatitude.HasValue || !viagem.DestinoLatitude.HasValue || pontos.Count < 2)
                return 100;

            // Simple check: distance traveled via GPS vs straight-line distance
            double distanciaReta = CalcularDistanciaKm(
                viagem.OrigemLatitude.Value, viagem.OrigemLongitude!.Value,
                viagem.DestinoLatitude.Value, viagem.DestinoLongitude!.Value);

            if (distanciaReta < 1) return 100;

            double distanciaPercorrida = 0.0;
            for (int i = 1; i < pontos.Count; i++) {
                distanciaPercorrida += CalcularDistanciaKm(
                    pontos[i - 1].Latitude, pontos[i - 1].Longitude,
                    pontos[i].Latitude, pontos[i].Longitude);
            }

            // Ratio > 1.5 means significant detour
            double ratio = distanciaPercorrida / distanciaReta;
            if (ratio <= 1.3) return 100;
            if (ratio <= 1.5) return 80;
            if (ratio <= 2.0) return 50;
            return 20;
        }

        private static double CalcularDistanciaKm(double lat1, double lon1, double lat2, double lon2) {
            const double R = 6371;
            double dLat = (lat2 - lat1) * Math.PI / 180;
            double dLon = (lon2 - lon1) * Math.PI / 180;
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private static PontuacaoViagemDto MapToDto(PontuacaoViagem p, DateTime dataViagem) =>
            new(p.ViagemId, p.MotoristaId, p.PontuacaoFinal,
                p.PontosVelocidade, p.PontosFreadas, p.PontosAceleracoes, p.PontosRota, dataViagem);
    }
}
