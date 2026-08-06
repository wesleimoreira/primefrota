using Domain.Core;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Plans;

namespace Domain.Entities {
    public class Empresa : Entity {
        public string Nome { get; private set; } = null!;
        public string NomeFantasia { get; private set; } = null!;
        public string CNPJ { get; private set; } = null!;
        public string? Telefone { get; private set; }
        public string Email { get; private set; } = null!;
        public string? LogoUrl { get; private set; }
        public string CorPrimaria { get; private set; } = null!;
        public TipoPlano Plano { get; private set; }
        public StatusEmpresa Status { get; private set; }
        public DateTime DataVencimentoPlano { get; private set; }
        public int LimiteVeiculosExtra { get; private set; }
        public int LimiteUsuariosExtra { get; private set; }
        public int LimiteMotoristasExtra { get; private set; }

        public int LimiteVeiculosEfetivo => PlanLimits.Get(Plano).Veiculos + LimiteVeiculosExtra;
        public int LimiteUsuariosEfetivo => PlanLimits.Get(Plano).Usuarios + LimiteUsuariosExtra;
        public int LimiteMotoristasEfetivo => PlanLimits.Get(Plano).Motoristas + LimiteMotoristasExtra;

        private readonly List<Pagamento> _pagamentos = new();
        public IReadOnlyCollection<Pagamento> Pagamentos => _pagamentos.AsReadOnly();

        // Construtor protegido para compatibilidade com EF Core
        protected Empresa() { }

        public Empresa(string nome, string nomeFantasia, string cnpj, string email) {
            DomainException.When(string.IsNullOrWhiteSpace(nome), "Nome é obrigatório.");
            DomainException.When(string.IsNullOrWhiteSpace(nomeFantasia), "Nome fantasia é obrigatório.");
            DomainException.When(string.IsNullOrWhiteSpace(cnpj), "CNPJ é obrigatório.");
            DomainException.When(!ValidarCnpj(cnpj), "CNPJ inválido.");
            DomainException.When(string.IsNullOrWhiteSpace(email), "E-mail é obrigatório.");

            Nome = nome;
            NomeFantasia = nomeFantasia;
            CNPJ = cnpj;
            Email = email;
            CorPrimaria = "#1a73e8";
            Plano = TipoPlano.Trial;
            Status = StatusEmpresa.Ativa;
            DataVencimentoPlano = DateTime.UtcNow.AddDays(7);
        }

        public void AtualizarPerfil(string nome, string nomeFantasia, string? telefone, string corPrimaria) {
            DomainException.When(string.IsNullOrWhiteSpace(nome), "Nome é obrigatório.");
            DomainException.When(string.IsNullOrWhiteSpace(nomeFantasia), "Nome fantasia é obrigatório.");

            Nome = nome;
            NomeFantasia = nomeFantasia;
            Telefone = telefone;
            CorPrimaria = string.IsNullOrWhiteSpace(corPrimaria) ? "#1a73e8" : corPrimaria;
            SetUpdatedAt();
        }

        public void AtualizarLogo(string? logoUrl) {
            LogoUrl = logoUrl;
            SetUpdatedAt();
        }

        public void AtualizarPlano(TipoPlano plano, DateTime dataVencimento) {
            Plano = plano;
            DataVencimentoPlano = dataVencimento;
            Status = StatusEmpresa.Ativa;
            SetUpdatedAt();
        }

        public void Suspender() {
            Status = StatusEmpresa.Suspensa;
            SetUpdatedAt();
        }

        public void Cancelar() {
            Status = StatusEmpresa.Cancelada;
            SetUpdatedAt();
        }

        public void Reativar() {
            Status = StatusEmpresa.Ativa;
            SetUpdatedAt();
        }

        public bool PlanoAtivo => Status == StatusEmpresa.Ativa && DataVencimentoPlano.AddDays(10) >= DateTime.UtcNow;

        /// <summary>
        /// Self-service: cliente altera seu próprio plano e extras.
        /// Não altera DataVencimentoPlano — cobrança ocorre no próximo PIX.
        /// </summary>
        public void AlterarPlanoSelfService(TipoPlano plano, int veiculosExtra, int usuariosExtra, int motoistasExtra) {
            Plano = plano;
            LimiteVeiculosExtra = Math.Max(0, veiculosExtra);
            LimiteUsuariosExtra = Math.Max(0, usuariosExtra);
            LimiteMotoristasExtra = Math.Max(0, motoistasExtra);
            SetUpdatedAt();
        }

        public void DefinirLimitesExtras(int veiculos, int usuarios, int motoristas) {
            DomainException.When(veiculos < 0 || usuarios < 0 || motoristas < 0, "Limites extras não podem ser negativos.");
            LimiteVeiculosExtra = veiculos;
            LimiteUsuariosExtra = usuarios;
            LimiteMotoristasExtra = motoristas;
            SetUpdatedAt();
        }

        public static bool ValidarCnpj(string cnpj) {
            string digits = new(cnpj.Where(char.IsDigit).ToArray());
            if (digits.Length != 14) return false;
            if (digits.Distinct().Count() == 1) return false;

            static int Calc(string d, int[] weights) => d.Select((c, i) => (c - '0') * weights[i]).Sum();

            static int Remainder(int sum) {
                int r = sum % 11;
                return r < 2 ? 0 : 11 - r;
            }

            int[] w1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            int[] w2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

            int d1 = Remainder(Calc(digits[..12], w1));
            if (d1 != digits[12] - '0') return false;

            int d2 = Remainder(Calc(digits[..13], w2));
            return d2 == digits[13] - '0';
        }
    }
}
