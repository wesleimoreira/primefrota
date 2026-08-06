using Domain.Core;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities {
    public class Manutencao : Entity {
        public Guid EmpresaId { get; private set; }
        public Guid VeiculoId { get; private set; }
        public Veiculo Veiculo { get; private set; } = null!;
        public string Descricao { get; private set; } = null!;
        public DateTime DataEntrada { get; private set; }
        public DateTime? DataSaida { get; private set; }
        public decimal CustoEstimado { get; private set; }
        public decimal? CustoFinal { get; private set; }
        public TipoManutencao Tipo { get; private set; }

        public bool Finalizada => DataSaida != null;     

        protected Manutencao() { }

        public Manutencao(Guid empresaId, Guid veiculoId, string descricao, DateTime dataEntrada, decimal custoEstimado, TipoManutencao tipo) {
            DomainException.When(string.IsNullOrEmpty(descricao), "Descrição é obrigatória.");
            DomainException.When(descricao?.Length < 10, "Descrição deve ter no mínimo 10 caracteres.");
            DomainException.When(custoEstimado < 0, "Custo estimado não pode ser negativo.");
            DomainException.When(dataEntrada > DateTime.Now, "Data de entrada não pode ser futura.");

            EmpresaId = empresaId;
            VeiculoId = veiculoId;
            Descricao = descricao ?? string.Empty;
            DataEntrada = dataEntrada;
            CustoEstimado = custoEstimado;
            Tipo = tipo;
        }

        public void Finalizar(DateTime dataSaida, decimal custoFinal) {
            DomainException.When(dataSaida < DataEntrada, "Data de saída não pode ser anterior à data de entrada.");
            DomainException.When(DataSaida != null, "Manutenção já foi finalizada.");
            DomainException.When(custoFinal < 0, "Custo final não pode ser negativo.");
            DataSaida = dataSaida;
            CustoFinal = custoFinal;
            SetUpdatedAt();
        }
    }
}
