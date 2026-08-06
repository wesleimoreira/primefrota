using Domain.Core;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities {
    public class Checklist : Entity {
        public Guid EmpresaId { get; private set; }
        public Guid VeiculoId { get; private set; }
        public Veiculo Veiculo { get; private set; } = null!;
        public Guid MotoristaId { get; private set; }
        public Motorista Motorista { get; private set; } = null!;
        public Guid? ViagemId { get; private set; }
        public Viagem? Viagem { get; private set; }
        public TipoChecklist Tipo { get; private set; }
        public StatusChecklist Status { get; private set; }
        public DateTime DataInspecao { get; private set; }
        public string? Observacoes { get; private set; }

        private readonly List<ChecklistResposta> _respostas = [];
        public IReadOnlyCollection<ChecklistResposta> Respostas => _respostas.AsReadOnly();

        public bool TodosConformes => _respostas.Count > 0 && _respostas.All(r => r.Conforme);
        public int TotalItens => _respostas.Count;
        public int ItensConformes => _respostas.Count(r => r.Conforme);

        protected Checklist() { }

        public Checklist(Guid empresaId, Guid veiculoId, Guid motoristaId, Guid? viagemId, TipoChecklist tipo, DateTime dataInspecao, string? observacoes = null) {
            EmpresaId = empresaId;
            VeiculoId = veiculoId;
            MotoristaId = motoristaId;
            ViagemId = viagemId;
            Tipo = tipo;
            Status = StatusChecklist.Pendente;
            DataInspecao = dataInspecao;
            Observacoes = observacoes;
        }

        public void Finalizar() {
            if (Status == StatusChecklist.Finalizado)
                throw new DomainException("Checklist já está finalizado.");
            Status = StatusChecklist.Finalizado;
            SetUpdatedAt();
        }

        public void AdicionarResposta(ChecklistResposta resposta) {
            resposta.SetChecklistId(Id);
            _respostas.Add(resposta);
        }

        public void AtualizarResposta(Guid respostaId, bool conforme) {
            if (Status == StatusChecklist.Finalizado)
                throw new DomainException("Não é possível alterar itens de um checklist finalizado.");
            ChecklistResposta resposta = _respostas.FirstOrDefault(r => r.Id == respostaId) ?? throw new DomainException("Item de checklist não encontrado.");
            resposta.MarcarConforme(conforme);
            SetUpdatedAt();
        }
    }
}
