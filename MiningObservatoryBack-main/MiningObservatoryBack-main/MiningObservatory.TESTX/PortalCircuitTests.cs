using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using MiningObservatory.Web.Infrastructure;
using MiningObservatory.Web.Infrastructure.Upload;

namespace MiningObservatory.TESTX;

public class PortalCircuitTests
{
    [Fact]
    public void PortalRenderMode_DisablesPrerender_ForInputFileCircuits()
    {
        var mode = Assert.IsType<InteractiveServerRenderMode>(PortalRenderMode.InteractiveServerNoPrerender);
        Assert.False(mode.Prerender);
    }

    [Fact]
    public void InputFileChange_FirstOrDefault_ReturnsNullWhenEmpty()
    {
        var args = new InputFileChangeEventArgs([]);
        Assert.Null(InputFileChange.FirstOrDefault(args));
        Assert.Empty(InputFileChange.All(args));
    }
}
