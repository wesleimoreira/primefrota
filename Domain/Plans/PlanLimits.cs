using Domain.Enums;

namespace Domain.Plans {
    public static class PlanLimits {
        private static readonly Dictionary<TipoPlano, (int Veiculos, int Usuarios, int Motoristas)> _limites = new() {
            { TipoPlano.Trial,        (5,    3,   10) },
            { TipoPlano.Essencial,    (10,   5,   25) },
            { TipoPlano.Profissional, (200,  50,  500) },
            { TipoPlano.Empresarial,  (300, 100, 1000) },
        };

        public static (int Veiculos, int Usuarios, int Motoristas) Get(TipoPlano plano) => _limites.TryGetValue(plano, out var l) ? l : (int.MaxValue, int.MaxValue, int.MaxValue);
    }
}
