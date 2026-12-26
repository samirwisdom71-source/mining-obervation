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
}
