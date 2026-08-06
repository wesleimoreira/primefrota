using Domain.Core;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities {
    public class Abastecimento : Entity {
        public Guid EmpresaId { get; private set; }
        public Guid VeiculoId { get; private set; }
        public Veiculo Veiculo { get; private set; } = null!;
        public Guid MotoristaId { get; private set; }
        public Motorista Motorista { get; private set; } = null!;
        public DateTime Data { get; private set; }
        public decimal Litros { get; private set; }
        public decimal ValorTotal { get; private set; }
        public int QuilometragemAtual { get; private set; }
        public TipoCombustivel TipoCombustivel { get; private set; }

        public decimal PrecoPorLitro => Litros > 0 ? Math.Round(ValorTotal / Litros, 2) : 0;

        protected Abastecimento() { }

        public Abastecimento(Guid empresaId, Guid veiculoId, Guid motoristaId, DateTime data, decimal litros, decimal valorTotal, int quilometragemAtual, TipoCombustivel tipoCombustivel) {
            DomainException.When(litros <= 0, "Litros deve ser maior que zero.");
            DomainException.When(valorTotal <= 0, "Valor total deve ser maior que zero.");
            DomainException.When(quilometragemAtual < 0, "Quilometragem não pode ser negativa.");
            DomainException.When(data > DateTime.Now, "Data do abastecimento não pode ser futura.");

            EmpresaId = empresaId;
            VeiculoId = veiculoId;
            MotoristaId = motoristaId;
            Data = data;
            Litros = litros;
            ValorTotal = valorTotal;
            QuilometragemAtual = quilometragemAtual;
            TipoCombustivel = tipoCombustivel;
        }
    }
}
