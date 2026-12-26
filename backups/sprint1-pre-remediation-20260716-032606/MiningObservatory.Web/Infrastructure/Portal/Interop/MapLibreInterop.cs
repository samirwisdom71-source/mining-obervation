using Microsoft.JSInterop;

namespace MiningObservatory.Web.Infrastructure.Portal.Interop;

public sealed class MapLibreInterop(IJSRuntime jsRuntime) : PortalJsInteropBase(jsRuntime)
{
    private const string Module = "./js/portal/maplibre-bridge.js";

    public ValueTask InitVectorMapAsync(string elementId, string styleUrl, double centerLng, double centerLat, int zoom = 9) =>
        InvokeVoidAsync(Module, "initVectorMap", elementId, styleUrl, centerLng, centerLat, zoom);

    public ValueTask DisposeMapAsync(string elementId) =>
        InvokeVoidAsync(Module, "dispose", elementId);
}
