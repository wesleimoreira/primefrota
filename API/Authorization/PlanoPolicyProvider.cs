using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace API.Authorization {
    /// <summary>
    /// Resolve dinamicamente políticas com o prefixo "PlanoMinimo:{TipoPlano}".
    /// Permite usar [RequirePlan(TipoPlano.Essencial)] sem registrar cada política
    /// manualmente — o provider constrói a política no momento da primeira requisição.
    /// </summary>
    public class PlanoPolicyProvider(IOptions<AuthorizationOptions> options)
        : IAuthorizationPolicyProvider {

        private const string Prefix = "PlanoMinimo:";
        private readonly DefaultAuthorizationPolicyProvider _default = new(options);

        public async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName) {
            if (policyName.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase)) {
                string planName = policyName[Prefix.Length..];
                if (Enum.TryParse<TipoPlano>(planName, out var plano)) {
                    return new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .AddRequirements(new PlanoRequirement(plano))
                        .Build();
                }
            }
            return await _default.GetPolicyAsync(policyName);
        }

        public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => _default.GetDefaultPolicyAsync();

        public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => _default.GetFallbackPolicyAsync();
    }
}
