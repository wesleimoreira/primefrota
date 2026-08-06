using System.Text.RegularExpressions;
using Domain.Exceptions;

namespace Domain.ValueObjects {
    public partial record Telefone {
        public string Valor { get; }

        public Telefone(string valor) {
            DomainException.When(string.IsNullOrWhiteSpace(valor), "Telefone não pode ser vazio.");

            // Remove tudo que não é dígito
            string apenasDigitos = ApenasDigitosRegex().Replace(valor, "");

            DomainException.When(apenasDigitos.Length < 10 || apenasDigitos.Length > 11, "Telefone deve ter 10 ou 11 dígitos.");

            Valor = apenasDigitos;
        }

        [GeneratedRegex(@"\D")]
        private static partial Regex ApenasDigitosRegex();

        public string Formatado =>
            Valor.Length == 11
                ? $"({Valor[..2]}) {Valor[2..7]}-{Valor[7..]}"
                : $"({Valor[..2]}) {Valor[2..6]}-{Valor[6..]}";

        public static implicit operator string(Telefone telefone) => telefone.Valor;
        public static implicit operator Telefone(string valor) => new(valor);

        public override string ToString() => Formatado;
    }
}
