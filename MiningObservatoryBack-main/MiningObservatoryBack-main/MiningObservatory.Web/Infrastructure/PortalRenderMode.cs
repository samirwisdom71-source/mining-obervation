using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace MiningObservatory.Web.Infrastructure;

/// <summary>
/// Portal pages must not prerender. InputFile wires JS to a DotNetObjectReference
/// during first render; prerender creates a discarded instance, so the next file
/// pick invokes NotifyChange on a disposed circuit and throws in blazor.web.js.
/// </summary>
public static class PortalRenderMode
{
    public static readonly IComponentRenderMode InteractiveServerNoPrerender =
        new InteractiveServerRenderMode(prerender: false);
}
