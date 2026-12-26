namespace MiningObservatory.Web.ViewModels.Public;

public class FacilityMapMarkerViewModel
{
    public int Id { get; set; }
    public string CompanyUserId { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string ImageSrc { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string ProfileUrl { get; set; } = string.Empty;
    /// <summary>Numeric FacilityLayerType or name string for JS layerKey().</summary>
    public int LayerType { get; set; }
    public string LayerLabel { get; set; } = string.Empty;
}

public class AboutObservatoryViewModel
{
    public string? ImageSrc { get; set; }
    public string AltText { get; set; } = string.Empty;
    public bool RequiresOfficialAsset { get; set; }
    public string? ContentNotes { get; set; }
    public string Heading { get; set; } = string.Empty;
    public string MiningSectorTitle { get; set; } = string.Empty;
    public string MiningSectorText { get; set; } = string.Empty;
    public string FnrcTitle { get; set; } = string.Empty;
    public string FnrcText { get; set; } = string.Empty;
}
