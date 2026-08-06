using Domain.Core;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities {
    public class AgendamentoManutencao : Entity {
        public Guid EmpresaId { get; private set; }
        public Guid VeiculoId { get; private set; }
        public Veiculo Veiculo { get; private set; } = null!;
        public string Descricao { get; private set; } = null!;
        public TipoManutencao TipoManutencao { get; private set; }
        public int? IntervaloKm { get; private set; }
        public int? IntervaloDias { get; private set; }
        public int? UltimaExecucaoKm { get; private set; }
        public DateTime? UltimaExecucaoData { get; private set; }
        public bool Ativo { get; private set; }

        public int? ProximaExecucaoKm => UltimaExecucaoKm.HasValue && IntervaloKm.HasValue ? UltimaExecucaoKm.Value + IntervaloKm.Value : null;

        public DateTime? ProximaExecucaoData => UltimaExecucaoData.HasValue && IntervaloDias.HasValue ? UltimaExecucaoData.Value.AddDays(IntervaloDias.Value) : null;
               

        protected AgendamentoManutencao() { }

        public AgendamentoManutencao(Guid empresaId, Guid veiculoId, string descricao, TipoManutencao tipoManutencao,
            int? intervaloKm, int? intervaloDias) {
            DomainException.When(string.IsNullOrWhiteSpace(descricao), "Descrição é obrigatória.");
            DomainException.When(!intervaloKm.HasValue && !intervaloDias.HasValue, "Pelo menos um intervalo (km ou dias) deve ser informado.");
            DomainException.When(intervaloKm.HasValue && intervaloKm.Value <= 0, "Intervalo em km deve ser maior que zero.");
            DomainException.When(intervaloDias.HasValue && intervaloDias.Value <= 0, "Intervalo em dias deve ser maior que zero.");

            EmpresaId = empresaId;
            VeiculoId = veiculoId;
            Descricao = descricao;
            TipoManutencao = tipoManutencao;
            IntervaloKm = intervaloKm;
            IntervaloDias = intervaloDias;
            Ativo = true;
        }

        public void RegistrarExecucao(int km, DateTime data) {
            DomainException.When(!Ativo, "Agendamento inativo não pode registrar execução.");
            DomainException.When(km < 0, "Quilometragem não pode ser negativa.");
            UltimaExecucaoKm = km;
            UltimaExecucaoData = data;
            SetUpdatedAt();
        }

        public void Ativar() { Ativo = true; SetUpdatedAt(); }
        public void Desativar() { Ativo = false; SetUpdatedAt(); }

        public void Atualizar(string descricao, int? intervaloKm, int? intervaloDias) {
            DomainException.When(string.IsNullOrWhiteSpace(descricao), "Descrição é obrigatória.");
            DomainException.When(!intervaloKm.HasValue && !intervaloDias.HasValue, "Pelo menos um intervalo (km ou dias) deve ser informado.");
            Descricao = descricao;
            IntervaloKm = intervaloKm;
            IntervaloDias = intervaloDias;
            SetUpdatedAt();
        }

        public bool EstaVencido(int kmAtual) {
            if (!Ativo) return false;
            if (ProximaExecucaoKm.HasValue && kmAtual >= ProximaExecucaoKm.Value) return true;
            if (ProximaExecucaoData.HasValue && DateTime.Today >= ProximaExecucaoData.Value) return true;
            return false;
        }
    }
}
