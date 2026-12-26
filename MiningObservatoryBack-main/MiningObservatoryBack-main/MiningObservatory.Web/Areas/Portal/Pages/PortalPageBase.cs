using System.Globalization;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.Web.Areas.Portal.Models;
using MiningObservatory.Web.Services.Portal;

namespace MiningObservatory.Web.Areas.Portal.Pages;

public abstract class PortalPageBase : ComponentBase
{
    [Inject] protected IPortalBreadcrumbService Breadcrumbs { get; set; } = default!;
    [Inject] protected IToastService Toasts { get; set; } = default!;
    [Inject] protected IPortalLoadingService Loading { get; set; } = default!;
    [Inject] protected IJSRuntime Js { get; set; } = default!;

    protected bool IsRtl =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("ar", StringComparison.OrdinalIgnoreCase);

    protected void SetBreadcrumbs(params (string text, string? href)[] items)
    {
        var list = items.Select((item, index) => new BreadcrumbItem
        {
            Text = item.text,
            Href = item.href,
            IsActive = index == items.Length - 1
        }).ToArray();
        Breadcrumbs.Set(list);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;
        Loading.Hide();
        try
        {
            await Js.InvokeVoidAsync("portalShell.hideLoading");
            await Js.InvokeVoidAsync("portalShell.syncPortalNavGroups");
        }
        catch
        {
            try
            {
                var module = await Js.InvokeAsync<IJSObjectReference>("import", "./js/portal/portal-shell.js");
                await module.InvokeVoidAsync("hideLoading");
                await module.InvokeVoidAsync("syncPortalNavGroups");
                await module.DisposeAsync();
            }
            catch
            {
                // optional
            }
        }
    }

    protected void NotifyError(Exception ex)
    {
        var message = ex switch
        {
            ValidationCustomException v => string.Join("; ", v.ValdationErrors),
            ValidationException fv => string.Join("; ", fv.Errors.Select(e => e.ErrorMessage)),
            BadRequestException b => b.Message,
            _ => ex.Message
        };
        Toasts.Error(message);
    }
}
