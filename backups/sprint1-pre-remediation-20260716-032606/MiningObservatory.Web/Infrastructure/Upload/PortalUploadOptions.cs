namespace MiningObservatory.Web.Infrastructure.Upload;

public sealed class PortalUploadOptions
{
    public const string SectionName = "PortalUpload";

    public long MaxImageBytes { get; set; } = 5 * 1024 * 1024;
    public long MaxDocumentBytes { get; set; } = 25 * 1024 * 1024;
    public long MaxVideoBytes { get; set; } = 20 * 1024 * 1024;

    public string[] AllowedImageTypes { get; set; } =
        ["image/jpeg", "image/png", "image/webp", "image/gif"];

    public string[] AllowedDocumentTypes { get; set; } =
        ["application/pdf", "application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document"];
}
