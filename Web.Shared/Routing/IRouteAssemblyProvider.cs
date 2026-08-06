using System.Reflection;

namespace Web.Shared.Routing;

/// <summary>
/// Permite que projetos host (Web.Browser, MAUI) registrem assemblies extras
/// para o Router Blazor varrer rotas além do Web.Shared.
/// </summary>
public interface IRouteAssemblyProvider
{
    IEnumerable<Assembly> GetAdditionalAssemblies();
}
