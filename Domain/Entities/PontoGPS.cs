using Domain.Core;
using Domain.Exceptions;

namespace Domain.Entities {
    public class PontoGPS : Entity {
        public Guid EmpresaId { get; private set; }
        public Guid ViagemId { get; private set; }
        public Viagem Viagem { get; private set; } = null!;
        public Guid VeiculoId { get; private set; }
        public Veiculo Veiculo { get; private set; } = null!;
        public double Latitude { get; private set; }
        public double Longitude { get; private set; }
        public double? Velocidade { get; private set; }
        public double? Altitude { get; private set; }
        public double? Precisao { get; private set; }
        public DateTime Timestamp { get; private set; }

        protected PontoGPS() { }

        public PontoGPS(Guid empresaId, Guid viagemId, Guid veiculoId, double latitude, double longitude, double? velocidade, double? altitude, double? precisao, DateTime timestamp) {
            DomainException.When(latitude < -90 || latitude > 90, "Latitude deve estar entre -90 e 90.");
            DomainException.When(longitude < -180 || longitude > 180, "Longitude deve estar entre -180 e 180.");
            DomainException.When(velocidade.HasValue && velocidade < 0, "Velocidade não pode ser negativa.");

            EmpresaId = empresaId;
            ViagemId = viagemId;
            VeiculoId = veiculoId;
            Latitude = latitude;
            Longitude = longitude;
            Velocidade = velocidade;
            Altitude = altitude;
            Precisao = precisao;
            Timestamp = timestamp;
        }
    }
}
