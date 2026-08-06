using Domain.Core;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities {
    public class Alerta : Entity {
        public Guid EmpresaId { get; private set; }
        public Guid? VeiculoId { get; private set; }
        public Guid? MotoristaId { get; private set; }
        public TipoAlerta Tipo { get; private set; }
        public GravidadeAlerta Gravidade { get; private set; }
        public string Mensagem { get; private set; } = null!;
        public bool Lido { get; private set; }
        public DateTime? NotificadoEm { get; private set; }

        protected Alerta() { }

        public Alerta(Guid empresaId, TipoAlerta tipo, GravidadeAlerta gravidade, string mensagem, Guid? veiculoId = null, Guid? motoristaId = null) {
            DomainException.When(string.IsNullOrWhiteSpace(mensagem), "Mensagem do alerta é obrigatória.");

            EmpresaId = empresaId;
            Tipo = tipo;
            Gravidade = gravidade;
            Mensagem = mensagem;
            VeiculoId = veiculoId;
            MotoristaId = motoristaId;
            Lido = false;
        }

        public void MarcarComoLido() { Lido = true; SetUpdatedAt(); }
        public void MarcarComoNotificado() { NotificadoEm = DateTime.UtcNow; SetUpdatedAt(); }
    }
}
