using Domain.Core;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities {
    public class Viagem : Entity {
        public Guid EmpresaId { get; private set; }
        public Guid VeiculoId { get; private set; }
        public Veiculo Veiculo { get; private set; } = null!;
        public Guid MotoristaId { get; private set; }
        public Motorista Motorista { get; private set; } = null!;
        public string Origem { get; private set; } = null!;
        public string Destino { get; private set; } = null!;
        public DateTime DataSaida { get; private set; }
        public DateTime? DataChegada { get; private set; }
        public int KmSaida { get; private set; }
        public int? KmChegada { get; private set; }
        public string? Observacoes { get; private set; }
        public StatusViagem Status { get; private set; }
        public double? OrigemLatitude { get; private set; }
        public double? OrigemLongitude { get; private set; }
        public double? DestinoLatitude { get; private set; }
        public double? DestinoLongitude { get; private set; }
        public double? DistanciaGpsKm { get; private set; }

        public int? DistanciaPercorrida => KmChegada.HasValue ? KmChegada.Value - KmSaida : null;

        protected Viagem() { }

        public Viagem(Guid empresaId, Guid veiculoId, Guid motoristaId, string origem, string destino,
            DateTime dataSaida, int kmSaida, string? observacoes = null) {
            DomainException.When(string.IsNullOrWhiteSpace(origem), "Origem é obrigatória.");
            DomainException.When(string.IsNullOrWhiteSpace(destino), "Destino é obrigatório.");
            DomainException.When(kmSaida < 0, "Quilometragem de saída não pode ser negativa.");

            EmpresaId = empresaId;
            VeiculoId = veiculoId;
            MotoristaId = motoristaId;
            Origem = origem;
            Destino = destino;
            DataSaida = dataSaida;
            KmSaida = kmSaida;
            Observacoes = observacoes;
            Status = StatusViagem.EmAndamento;
        }

        public void Finalizar(DateTime dataChegada, int kmChegada) {
            DomainException.When(Status != StatusViagem.EmAndamento, "Apenas viagens em andamento podem ser finalizadas.");
            DomainException.When(dataChegada < DataSaida, "Data de chegada não pode ser anterior à data de saída.");
            DomainException.When(kmChegada <= KmSaida, "Quilometragem de chegada deve ser maior que a de saída.");
            DataChegada = dataChegada;
            KmChegada = kmChegada;
            Status = StatusViagem.Finalizada;
            SetUpdatedAt();
        }

        public void Cancelar() {
            DomainException.When(Status != StatusViagem.EmAndamento, "Apenas viagens em andamento podem ser canceladas.");
            Status = StatusViagem.Cancelada;
            SetUpdatedAt();
        }

        public void AtualizarCoordenadas(double? origemLat, double? origemLng, double? destLat, double? destLng) {
            OrigemLatitude = origemLat;
            OrigemLongitude = origemLng;
            DestinoLatitude = destLat;
            DestinoLongitude = destLng;
            SetUpdatedAt();
        }

        public void RegistrarDistanciaGps(double distanciaKm) {
            DomainException.When(distanciaKm < 0, "Distância GPS não pode ser negativa.");
            DistanciaGpsKm = distanciaKm;
            SetUpdatedAt();
        }
    }
}
