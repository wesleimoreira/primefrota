using System.Text.RegularExpressions;
using Domain.Exceptions;

namespace Domain.ValueObjects {
    public partial record Email {
        public string Valor { get; }

        public Email(string valor) {
            DomainException.When(string.IsNullOrWhiteSpace(valor), "Email não pode ser vazio.");

            string emailNormalizado = valor.Trim().ToLowerInvariant();

            DomainException.When(!EmailRegex().IsMatch(emailNormalizado), "Formato de email inválido.");

            Valor = emailNormalizado;
        }

        [GeneratedRegex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")]
        private static partial Regex EmailRegex();

        public static implicit operator string(Email email) => email.Valor;
        public static implicit operator Email(string valor) => new Email(valor);

        public override string ToString() => Valor;
    }
}
