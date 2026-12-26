using Microsoft.AspNetCore.Components.Forms;

namespace MiningObservatory.Web.Infrastructure.Upload;

public static class InputFileChange
{
    public static IBrowserFile? FirstOrDefault(InputFileChangeEventArgs e) =>
        e.FileCount > 0 ? e.File : null;

    public static IReadOnlyList<IBrowserFile> All(InputFileChangeEventArgs e)
    {
        if (e.FileCount <= 0)
            return [];

        return e.GetMultipleFiles(e.FileCount);
    }
}
