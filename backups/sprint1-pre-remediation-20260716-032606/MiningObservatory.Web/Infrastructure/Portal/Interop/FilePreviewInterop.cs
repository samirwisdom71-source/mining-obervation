using Microsoft.JSInterop;

namespace MiningObservatory.Web.Infrastructure.Portal.Interop;

public sealed class FilePreviewInterop(IJSRuntime jsRuntime) : PortalJsInteropBase(jsRuntime)
{
    private const string Module = "./js/portal/file-preview-bridge.js";

    public ValueTask PreviewImageAsync(string elementId, string objectUrl) =>
        InvokeVoidAsync(Module, "previewImage", elementId, objectUrl);

    public ValueTask RevokeObjectUrlAsync(string objectUrl) =>
        InvokeVoidAsync(Module, "revokeObjectUrl", objectUrl);
}
