using Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace API.Authorization {
    /// <summary>
    /// Requisito de autorização: empresa deve ter o plano mínimo especificado
    /// e o plano deve estar ativo (não expirado, não suspenso).
    /// </summary>
    public class PlanoRequirement(TipoPlano minimumPlan) : IAuthorizationRequirement {
        public TipoPlano MinimumPlan => minimumPlan;
    }
}
