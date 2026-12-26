namespace MiningObservatory.Web.ViewModels.Public;

public sealed class PublicImageViewModel
{
    public required string Src { get; init; }
    public string? Alt { get; init; }
    public string? CssClass { get; init; }
    public int? Width { get; init; }
    public int? Height { get; init; }
    public bool Lazy { get; init; } = true;
    public string FallbackSrc { get; init; } = "/images/placeholders/generic.svg";
}
