using Domain.Core;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities {
    public class Pneu : Entity {
        public Guid EmpresaId { get; private set; }
        public Guid? VeiculoId { get; private set; }
        public Veiculo? Veiculo { get; private set; }
        public string? Posicao { get; private set; }
        public string Marca { get; private set; } = null!;
        public string Modelo { get; private set; } = null!;
        public DateTime? DataInstalacao { get; private set; }
        public int? KmInstalacao { get; private set; }
        public int VidaUtilKm { get; private set; }
        public StatusPneu Status { get; private set; }

        protected Pneu() { }

        public Pneu(Guid empresaId, string marca, string modelo, int vidaUtilKm) {
            DomainException.When(string.IsNullOrWhiteSpace(marca), "Marca é obrigatória.");
            DomainException.When(string.IsNullOrWhiteSpace(modelo), "Modelo é obrigatório.");
            DomainException.When(vidaUtilKm <= 0, "Vida útil em km deve ser maior que zero.");

            EmpresaId = empresaId;
            Marca = marca;
            Modelo = modelo;
            VidaUtilKm = vidaUtilKm;
            Status = StatusPneu.EmEstoque;
        }

        public void Instalar(Guid veiculoId, string posicao, int kmAtual) {
            DomainException.When(Status != StatusPneu.EmEstoque, "Apenas pneus em estoque podem ser instalados.");
            DomainException.When(string.IsNullOrWhiteSpace(posicao), "Posição é obrigatória.");
            VeiculoId = veiculoId;
            Posicao = posicao;
            DataInstalacao = DateTime.UtcNow;
            KmInstalacao = kmAtual;
            Status = StatusPneu.EmUso;
            SetUpdatedAt();
        }

        public void Remover() {
            DomainException.When(Status != StatusPneu.EmUso, "Apenas pneus em uso podem ser removidos.");
            VeiculoId = null;
            Posicao = null;
            Status = StatusPneu.EmEstoque;
            SetUpdatedAt();
        }

        public void Descartar() {
            DomainException.When(Status == StatusPneu.Descartado, "Pneu já foi descartado.");
            VeiculoId = null;
            Posicao = null;
            Status = StatusPneu.Descartado;
            SetUpdatedAt();
        }

        public void AlterarPosicao(string novaPosicao) {
            DomainException.When(Status != StatusPneu.EmUso, "Apenas pneus em uso podem ter a posição alterada.");
            DomainException.When(string.IsNullOrWhiteSpace(novaPosicao), "Nova posição é obrigatória.");
            Posicao = novaPosicao;
            SetUpdatedAt();
        }

        public decimal PercentualVidaUtil(int kmAtual) {
            if (!KmInstalacao.HasValue || VidaUtilKm <= 0) return 0;
            int usado = kmAtual - KmInstalacao.Value;
            if (usado <= 0) return 0;
            return Math.Round((decimal)usado / VidaUtilKm * 100, 2);
        }

        public bool AlertaDesgaste(int kmAtual) => PercentualVidaUtil(kmAtual) >= 80;
    }
}
