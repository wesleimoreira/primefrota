using Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Services {
    public class TenantService(IHttpContextAccessor httpContextAccessor) : ITenantService {
        // Key kept in sync with TenantResolutionMiddleware.EmpresaIdKey.
        // Defined here as a literal to avoid a cross-project reference from Infrastructure → API.
        private const string EmpresaIdKey = "TenantEmpresaId";

        public Guid? GetEmpresaId() {
            // Priority 1: value set by TenantResolutionMiddleware (read from DB).
            // This is the authoritative source and overrides whatever the JWT claim says.
            if (httpContextAccessor.HttpContext?.Items[EmpresaIdKey] is Guid id)
                return id == Guid.Empty ? null : id;

            // Priority 2: JWT claim (fallback for anonymous endpoints or background services
            // where the middleware did not set the Items key).
            string? claim = httpContextAccessor.HttpContext?.User?.FindFirst("empresaId")?.Value;
            if (Guid.TryParse(claim, out Guid empresaId) && empresaId != Guid.Empty)
                return empresaId;

            return null;
        }
    }
}
