using System.IdentityModel.Tokens.Jwt;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace API.Middleware {
    /// <summary>
    /// Resolves the current tenant (EmpresaId) from the database on every authenticated request.
    ///
    /// Why not rely solely on the JWT claim?
    /// The JWT embeds empresaId at issuance time. If the value changes in the database
    /// (e.g., a migration fixes a Guid.Empty value), the old JWT keeps the stale value
    /// for its entire lifetime. This middleware overrides the JWT claim with the
    /// authoritative value from the database, making tenant resolution always current.
    ///
    /// Circular dependency avoidance:
    /// AppDbContext depends on ITenantService. If TenantService queried AppDbContext,
    /// we would have a circular dependency. Instead, this middleware uses a *separate*
    /// DI scope to look up the user, so the request-scope AppDbContext (used by
    /// controllers/services) is constructed AFTER HttpContext.Items["TenantEmpresaId"]
    /// is already set — and TenantService reads from that key first.
    /// </summary>
    public class TenantResolutionMiddleware(RequestDelegate next, IServiceProvider serviceProvider) {
        public const string EmpresaIdKey = "TenantEmpresaId";

        public async Task InvokeAsync(HttpContext context) {
            if (context.User.Identity?.IsAuthenticated == true) {
                // Master não tem tenant — pula resolução
                if (context.User.IsInRole("Master")) {
                    await next(context);
                    return;
                }

                var userId = context.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

                if (!string.IsNullOrEmpty(userId)) {
                    // Use a separate scope so the user lookup doesn't share the same
                    // AppDbContext instance that controllers/services will use later.
                    // This prevents the circular AppDbContext → ITenantService → AppDbContext.
                    await using var scope = serviceProvider.CreateAsyncScope();
                    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                    var user = await userManager.FindByIdAsync(userId);

                    if (user is not null && user.EmpresaId != Guid.Empty) {
                        context.Items[EmpresaIdKey] = user.EmpresaId;
                    }
                }
            }

            await next(context);
        }
    }
}
