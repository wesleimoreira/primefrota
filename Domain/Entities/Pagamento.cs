using Domain.Core;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities {
    public class Pagamento : Entity {
        public Guid EmpresaId { get; private set; }
        public Empresa Empresa { get; private set; } = null!;
        public TipoPlano Plano { get; private set; }
        public decimal Valor { get; private set; }
        public string Referencia { get; private set; } = null!;
        public DateTime DataVencimento { get; private set; }
        public DateTime? DataPagamento { get; private set; }
        public StatusPagamentoEmpresa Status { get; private set; }

        protected Pagamento() { }

        public Pagamento(Guid empresaId, TipoPlano plano, decimal valor,
            string referencia, DateTime dataVencimento) {
            DomainException.When(valor <= 0, "Valor do pagamento deve ser maior que zero.");
            DomainException.When(string.IsNullOrWhiteSpace(referencia), "Referência é obrigatória.");

            EmpresaId = empresaId;
            Plano = plano;
            Valor = valor;
            Referencia = referencia;
            DataVencimento = dataVencimento;
            Status = StatusPagamentoEmpresa.Pendente;
        }

        public void Pagar() {
            DomainException.When(Status == StatusPagamentoEmpresa.Pago, "Pagamento já foi confirmado.");
            Status = StatusPagamentoEmpresa.Pago;
            DataPagamento = DateTime.UtcNow;
            SetUpdatedAt();
        }

        public void MarcarComoAtrasado() {
            if (Status == StatusPagamentoEmpresa.Pendente && DateTime.UtcNow > DataVencimento) {
                Status = StatusPagamentoEmpresa.Atrasado;
                SetUpdatedAt();
            }
        }

        public bool EstaAtrasado => Status == StatusPagamentoEmpresa.Pendente && DateTime.UtcNow > DataVencimento;
    }
}
