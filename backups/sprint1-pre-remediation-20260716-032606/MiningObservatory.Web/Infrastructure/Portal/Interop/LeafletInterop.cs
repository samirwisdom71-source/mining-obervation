using Microsoft.JSInterop;

namespace MiningObservatory.Web.Infrastructure.Portal.Interop;

public sealed class LeafletInterop(IJSRuntime jsRuntime) : PortalJsInteropBase(jsRuntime)
{
    private const string Module = "./js/portal/leaflet-bridge.js";

    public ValueTask InitMapAsync(string elementId, double lat, double lng, int zoom = 10) =>
        InvokeVoidAsync(Module, "initMap", elementId, lat, lng, zoom);

    public ValueTask SetMarkerAsync(string elementId, double lat, double lng, string? popup) =>
        InvokeVoidAsync(Module, "setMarker", elementId, lat, lng, popup);

    public ValueTask DisposeMapAsync(string elementId) =>
        InvokeVoidAsync(Module, "dispose", elementId);

    public ValueTask InitPickerAsync(string elementId, double lat, double lng, int zoom, object dotNetRef) =>
        InvokeVoidAsync(Module, "initPicker", elementId, lat, lng, zoom, dotNetRef);

    public ValueTask SetPickerMarkerAsync(string elementId, double lat, double lng) =>
        InvokeVoidAsync(Module, "setPickerMarker", elementId, lat, lng);
}
