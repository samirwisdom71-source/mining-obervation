using Microsoft.JSInterop;

namespace MiningObservatory.Web.Infrastructure.Portal.Interop;

public sealed class RichTextEditorInterop(IJSRuntime jsRuntime) : PortalJsInteropBase(jsRuntime)
{
    private const string Module = "./js/portal/rich-text-bridge.js";

    public ValueTask InitEditorAsync(string elementId, string? initialHtml, bool isRtl) =>
        InvokeVoidAsync(Module, "init", elementId, initialHtml ?? "", isRtl);

    public async ValueTask<string?> GetHtmlAsync(string elementId)
    {
        return await InvokeAsync<string>(Module, "getHtml", elementId);
    }

    public ValueTask DestroyEditorAsync(string elementId) =>
        InvokeVoidAsync(Module, "destroy", elementId);
}
