using Microsoft.JSInterop;

namespace MiningObservatory.Web.Infrastructure.Portal.Interop;

public abstract class PortalJsInteropBase(IJSRuntime jsRuntime)
{
    protected IJSRuntime Js { get; } = jsRuntime;

    protected async ValueTask<T?> InvokeAsync<T>(string modulePath, string method, params object?[] args)
    {
        try
        {
            var module = await Js.InvokeAsync<IJSObjectReference>("import", modulePath);
            var result = await module.InvokeAsync<T>(method, args);
            await module.DisposeAsync();
            return result;
        }
        catch (Exception ex) when (IsBenignJsInteropFailure(ex))
        {
            return default;
        }
    }

    protected async ValueTask InvokeVoidAsync(string modulePath, string method, params object?[] args)
    {
        try
        {
            var module = await Js.InvokeAsync<IJSObjectReference>("import", modulePath);
            await module.InvokeVoidAsync(method, args);
            await module.DisposeAsync();
        }
        catch (Exception ex) when (IsBenignJsInteropFailure(ex))
        {
            // Prerender, disconnect, or missing library — safe to ignore.
        }
    }

    private static bool IsBenignJsInteropFailure(Exception ex) =>
        ex is JSException
        or InvalidOperationException
        or JSDisconnectedException
        or ObjectDisposedException;
}
