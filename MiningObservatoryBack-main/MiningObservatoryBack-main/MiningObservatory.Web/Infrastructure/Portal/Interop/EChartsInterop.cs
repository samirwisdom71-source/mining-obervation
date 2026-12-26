using Microsoft.JSInterop;

namespace MiningObservatory.Web.Infrastructure.Portal.Interop;

public sealed class EChartsInterop(IJSRuntime jsRuntime) : PortalJsInteropBase(jsRuntime)
{
    private const string Module = "./js/portal/echarts-bridge.js";

    public ValueTask InitChartAsync(string elementId, object options) =>
        InvokeVoidAsync(Module, "initChart", elementId, options);

    public ValueTask ResizeAsync(string elementId) =>
        InvokeVoidAsync(Module, "resize", elementId);

    public ValueTask DisposeChartAsync(string elementId) =>
        InvokeVoidAsync(Module, "dispose", elementId);
}
