using Microsoft.AspNetCore.Components.Forms;

namespace MiningObservatory.Web.Infrastructure.Upload;

public static class PortalUploadGuard
{
    public static (bool Ok, string? Error) ValidateImage(IBrowserFile? file, PortalUploadOptions options)
    {
        if (file is null) return (true, null);
        if (file.Size == 0) return (false, "Empty file.");
        if (file.Size > options.MaxImageBytes)
            return (false, $"Image exceeds {options.MaxImageBytes / (1024 * 1024)} MB.");
        if (!options.AllowedImageTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
            return (false, "Invalid image type.");
        return (true, null);
    }

    public static (bool Ok, string? Error) ValidateDocument(IBrowserFile? file, PortalUploadOptions options)
    {
        if (file is null) return (true, null);
        if (file.Size > options.MaxDocumentBytes)
            return (false, $"File exceeds {options.MaxDocumentBytes / (1024 * 1024)} MB.");
        if (!options.AllowedDocumentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
            return (false, "Invalid document type.");
        return (true, null);
    }
}
