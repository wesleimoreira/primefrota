using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace API.Authorization {
    /// <summary>
    /// Verifica o plano da empresa consultando o banco a cada request.
    /// Lê empresaId do JWT e consulta Empresa diretamente — sem depender de claims
    /// de plano no token, que poderiam ficar obsoletos durante os 60 min de vida do AT.
    /// </summary>
    public class PlanoHandler(AppDbContext dbContext) : AuthorizationHandler<PlanoRequirement> {
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context, PlanoRequirement requirement) {

            // Master tem acesso irrestrito — não possui empresa no banco
            if (context.User.IsInRole("Master")) {
                context.Succeed(requirement);
                return;
            }

            // Tenta obter EmpresaId da resolução de tenant feita pelo middleware (HttpContext.Items)
            Guid? empresaId = null;

            if (context.Resource is Microsoft.AspNetCore.Http.HttpContext httpContext &&
                httpContext.Items.TryGetValue(API.Middleware.TenantResolutionMiddleware.EmpresaIdKey, out var idObj) &&
                idObj is Guid idGuid)
            {
                empresaId = idGuid;
            }
            else if (context.Resource is Microsoft.AspNetCore.Mvc.Filters.AuthorizationFilterContext mvcCtx &&
                mvcCtx.HttpContext.Items.TryGetValue(API.Middleware.TenantResolutionMiddleware.EmpresaIdKey, out var idObj2) &&
                idObj2 is Guid idGuid2)
            {
                empresaId = idGuid2;
            }

            // Fallback para claim no JWT se o middleware não estiver disponível
            if (empresaId == null) {
                string? empresaIdClaim = context.User.FindFirst("empresaId")?.Value;
                if (!Guid.TryParse(empresaIdClaim, out var parsed) || parsed == Guid.Empty) {
                    context.Fail(new AuthorizationFailureReason(this,
                        "Claim 'empresaId' ausente. Faça login novamente."));
                    return;
                }
                empresaId = parsed;
            }

            Empresa? empresa = await dbContext.Empresas
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.Id == empresaId.Value);

            if (empresa == null) {
                context.Fail(new AuthorizationFailureReason(this, "Empresa não encontrada."));
                return;
            }

            if (!empresa.PlanoAtivo) {
                context.Fail(new AuthorizationFailureReason(this,
                    "Plano expirado ou empresa suspensa."));
                return;
            }

            if (empresa.Plano < requirement.MinimumPlan) {
                context.Fail(new AuthorizationFailureReason(this,
                    $"Esta funcionalidade requer o plano '{requirement.MinimumPlan}' ou superior."));
                return;
            }

            context.Succeed(requirement);
        }
    }
}
