using Microsoft.AspNetCore.Components;

namespace MiningObservatory.Web.Areas.Portal.Models;

public sealed class BreadcrumbItem
{
    public string Text { get; init; } = string.Empty;
    public string? Href { get; init; }
    public bool IsActive { get; init; }
}

public sealed class ToastMessage
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Message { get; init; } = string.Empty;
    public ToastLevel Level { get; init; } = ToastLevel.Info;
    public int DurationMs { get; init; } = 5000;
}

public enum ToastLevel
{
    Info,
    Success,
    Warning,
    Danger
}

public sealed class ConfirmDialogOptions
{
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string ConfirmText { get; init; } = "Confirm";
    public string CancelText { get; init; } = "Cancel";
    public bool IsDanger { get; init; }
}

public sealed class ModalRequest
{
    public string Title { get; init; } = string.Empty;
    public RenderFragment? Body { get; init; }
    public string? SizeClass { get; init; }
}

public sealed class DataGridColumn<TItem>
{
    public string Header { get; init; } = string.Empty;
    public Func<TItem, object?>? ValueSelector { get; init; }
    public string? CssClass { get; init; }
    public bool Sortable { get; init; }
}

public sealed class MultilingualText
{
    public string Arabic { get; set; } = string.Empty;
    public string English { get; set; } = string.Empty;
}
