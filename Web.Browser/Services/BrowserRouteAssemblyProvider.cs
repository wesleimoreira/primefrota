using System.Reflection;
using Web.Shared.Routing;

namespace Web.Browser.Services;

/// <summary>
/// Fornece o assembly do Web.Browser para o Router do Blazor varrer
/// páginas exclusivas do browser (ex: LandingPage).
/// </summary>
public class BrowserRouteAssemblyProvider : IRouteAssemblyProvider
{
    public IEnumerable<Assembly> GetAdditionalAssemblies() =>
        [typeof(BrowserRouteAssemblyProvider).Assembly];
}
