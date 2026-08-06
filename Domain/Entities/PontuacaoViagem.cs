using Domain.Core;
using Domain.Exceptions;

namespace Domain.Entities {
    public class PontuacaoViagem : Entity {
        public Guid EmpresaId { get; private set; }
        public Guid ViagemId { get; private set; }
        public Viagem Viagem { get; private set; } = null!;
        public Guid MotoristaId { get; private set; }
        public Motorista Motorista { get; private set; } = null!;
        public double PontuacaoFinal { get; private set; }
        public double PontosVelocidade { get; private set; }
        public double PontosFreadas { get; private set; }
        public double PontosAceleracoes { get; private set; }
        public double PontosRota { get; private set; }

        protected PontuacaoViagem() { }

        public PontuacaoViagem(Guid empresaId, Guid viagemId, Guid motoristaId, double pontosVelocidade, double pontosFreadas, double pontosAceleracoes, double pontosRota) {
            DomainException.When(pontosVelocidade < 0 || pontosVelocidade > 100, "Pontos de velocidade devem estar entre 0 e 100.");
            DomainException.When(pontosFreadas < 0 || pontosFreadas > 100, "Pontos de freadas devem estar entre 0 e 100.");
            DomainException.When(pontosAceleracoes < 0 || pontosAceleracoes > 100, "Pontos de aceleracoes devem estar entre 0 e 100.");
            DomainException.When(pontosRota < 0 || pontosRota > 100, "Pontos de rota devem estar entre 0 e 100.");

            EmpresaId = empresaId;
            ViagemId = viagemId;
            MotoristaId = motoristaId;
            PontosVelocidade = pontosVelocidade;
            PontosFreadas = pontosFreadas;
            PontosAceleracoes = pontosAceleracoes;
            PontosRota = pontosRota;
            PontuacaoFinal = Math.Round(
                pontosVelocidade * 0.30 + pontosFreadas * 0.30 +
                pontosAceleracoes * 0.20 + pontosRota * 0.20, 1);
        }
    }
}
