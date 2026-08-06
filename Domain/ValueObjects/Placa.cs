using System.Text.RegularExpressions;
using Domain.Exceptions;

namespace Domain.ValueObjects {
    public partial record Placa {
        private string Valor { get; }

        public Placa(string valor) {
            DomainException.When(string.IsNullOrWhiteSpace(valor), "A placa não pode ser vazia.");

            // Remove traços e espaços para padronizar
            string placaLimpa = valor.Replace("-", "").Replace(" ", "").ToUpper();

            // Padrão: 3 letras + 4 números OU 3 letras + 1 número + 1 letra + 2 números
            bool padraoMercosulOuAntigo = MyRegex().IsMatch(placaLimpa);

            DomainException.When(!padraoMercosulOuAntigo, "Formato de placa inválido.");

            Valor = placaLimpa;
        }

        [GeneratedRegex(@"^[a-zA-Z]{3}[0-9][A-Za-z0-9][0-9]{2}$")]
        private static partial Regex MyRegex();

        public static implicit operator string(Placa placa) => placa.Valor;

        public static implicit operator Placa(string valor) => new(valor);
    }
}

