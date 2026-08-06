using Domain.Core;
using Domain.Exceptions;

namespace Domain.Entities {
    public class Multa : Entity {
        public Guid EmpresaId { get; private set; }
        public Guid VeiculoId { get; private set; }
        public Veiculo Veiculo { get; private set; } = null!;
        public Guid MotoristaId { get; private set; }
        public Motorista Motorista { get; private set; } = null!;
        public DateTime DataOcorrencia { get; private set; }
        public string Descricao { get; private set; } = null!;
        public string Local { get; private set; } = null!;
        public decimal Valor { get; private set; }
        public int Pontos { get; private set; }
        public bool Paga { get; private set; }

        protected Multa() { }

        public Multa(Guid empresaId, Guid veiculoId, Guid motoristaId, DateTime dataOcorrencia, string descricao,
            string local, decimal valor, int pontos) {
            DomainException.When(dataOcorrencia > DateTime.Now, "Data da ocorrência não pode ser futura.");
            DomainException.When(string.IsNullOrWhiteSpace(descricao), "Descrição é obrigatória.");
            DomainException.When(descricao?.Length < 5, "Descrição deve ter no mínimo 5 caracteres.");
            DomainException.When(string.IsNullOrWhiteSpace(local), "Local é obrigatório.");
            DomainException.When(valor <= 0, "Valor deve ser maior que zero.");
            DomainException.When(pontos < 0 || pontos > 7, "Pontos devem estar entre 0 e 7.");

            EmpresaId = empresaId;
            VeiculoId = veiculoId;
            MotoristaId = motoristaId;
            DataOcorrencia = dataOcorrencia;
            Descricao = descricao ?? string.Empty;
            Local = local;
            Valor = valor;
            Pontos = pontos;
            Paga = false;
        }

        public void Pagar() {
            DomainException.When(Paga, "Esta multa já foi paga.");
            Paga = true;
            SetUpdatedAt();
        }
    }
}
