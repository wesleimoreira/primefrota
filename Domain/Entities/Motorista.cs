using Domain.Core;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Entities {
    public class Motorista : Entity {
        public Guid EmpresaId { get; private set; }
        public string Nome { get; private set; } = null!;
        public string CNH { get; private set; } = null!;
        public Telefone Telefone { get; private set; } = null!;
        public Email Email { get; private set; } = null!;
        public StatusMotorista Status { get; private set; }
        public DateTime ValidadeCNH { get; private set; }
        public CategoriaCNH CategoriaCNH { get; private set; }
        public int PontosAcumulados { get; private set; }

        public bool CNHValida => ValidadeCNH >= DateTime.Today;

        protected Motorista() { }

        public Motorista(Guid empresaId, string nome, string cnh, string telefone, string email, DateTime validadeCNH, CategoriaCNH categoriaCNH = CategoriaCNH.B) {
            ValidateDomain(nome, cnh);
            DomainException.When(validadeCNH < DateTime.Today, "A validade da CNH não pode estar vencida.");

            EmpresaId = empresaId;
            Nome = nome;
            CNH = cnh;
            Telefone = new Telefone(telefone);
            Email = new Email(email);
            ValidadeCNH = validadeCNH;
            CategoriaCNH = categoriaCNH;
            Status = StatusMotorista.Ativo;
            PontosAcumulados = 0;
        }

        public void Ativar() {
            Status = StatusMotorista.Ativo;
            SetUpdatedAt();
        }

        public void Desativar() {
            Status = StatusMotorista.Inativo;
            SetUpdatedAt();
        }

        public void Atualizar(string nome, string telefone, string email, DateTime? validadeCNH = null,
            CategoriaCNH? categoriaCNH = null) {
            DomainException.When(string.IsNullOrEmpty(nome), "Nome é obrigatório.");
            Nome = nome;
            Telefone = new Telefone(telefone);
            Email = new Email(email);
            if (validadeCNH.HasValue) ValidadeCNH = validadeCNH.Value;
            if (categoriaCNH.HasValue) CategoriaCNH = categoriaCNH.Value;
            SetUpdatedAt();
        }

        public void AtualizarPontos(int pontos) {
            PontosAcumulados = pontos;
            SetUpdatedAt();
        }

        public bool TemCategoriaSuficiente(CategoriaCNH minima) {
            if (minima == CategoriaCNH.A) return CategoriaCNH == CategoriaCNH.A;
            if (CategoriaCNH == CategoriaCNH.A) return false;
            return CategoriaCNH >= minima;
        }

        private static void ValidateDomain(string nome, string cnh) {
            DomainException.When(string.IsNullOrEmpty(nome), "Nome é obrigatório.");
            DomainException.When(string.IsNullOrEmpty(cnh), "CNH é obrigatória.");
            DomainException.When(cnh.Length != 11, "CNH deve ter 11 dígitos.");
            DomainException.When(!cnh.All(char.IsDigit), "CNH deve conter apenas dígitos.");
        }
    }
}
