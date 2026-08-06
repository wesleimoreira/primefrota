using Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace API.Authorization {
    /// <summary>
    /// Restringe o acesso a um endpoint ou controller ao plano mínimo especificado.
    /// Requer que o claim "planoAtivo" seja true e "plano" >= minimumPlan.
    ///
    /// Uso:
    ///   [RequirePlan(TipoPlano.Essencial)]   // GPS, Relatórios, Exportação
    ///   [RequirePlan(TipoPlano.Profissional)] // Score, Integrações externas
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class RequirePlanAttribute(TipoPlano minimumPlan) : AuthorizeAttribute($"PlanoMinimo:{minimumPlan}") {

        public TipoPlano MinimumPlan => minimumPlan;
    }
}
