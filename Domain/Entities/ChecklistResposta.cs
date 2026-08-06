using Domain.Core;

namespace Domain.Entities {
    public class ChecklistResposta : Entity {
        public Guid ChecklistId { get; private set; }
        public Checklist Checklist { get; private set; } = null!;
        public string Descricao { get; private set; } = string.Empty;
        public bool Conforme { get; private set; }
        public string? Observacao { get; private set; }

        protected ChecklistResposta() { }

        public ChecklistResposta(string descricao, bool conforme = false, string? observacao = null) {
            Descricao = descricao;
            Conforme = conforme;
            Observacao = observacao;
        }

        internal void SetChecklistId(Guid checklistId) {
            ChecklistId = checklistId;
        }

        public void MarcarConforme(bool conforme) {
            Conforme = conforme;
            SetUpdatedAt();
        }
    }
}
