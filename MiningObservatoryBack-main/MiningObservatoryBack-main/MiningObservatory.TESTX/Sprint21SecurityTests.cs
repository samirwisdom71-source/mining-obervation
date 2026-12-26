using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Repositories;
using MiningObservatory.Web.Infrastructure;
using MiningObservatory.Web.Infrastructure.Upload;
using Xunit;

namespace MiningObservatory.TESTX;

/// <summary>
/// Sprint 2.1 focused verification: public visibility rules, approved location/ore-grade
/// filtering, PowerPoint AwaitingPdf behaviour, and portal upload validation.
/// </summary>
public class Sprint21SecurityTests
{
    // ---------- Study attachment public visibility rule ----------

    [Theory]
    [InlineData(true, StudyAttachmentPublicationStatus.Published, false, true)]   // normal PDF/doc, published
    [InlineData(true, StudyAttachmentPublicationStatus.Draft, false, true)]       // viewable, no conversion needed
    [InlineData(true, StudyAttachmentPublicationStatus.AwaitingPdf, true, false)] // PPT awaiting pdf -> hidden
    [InlineData(true, StudyAttachmentPublicationStatus.Published, true, true)]    // PPT with published PDF -> shown
    [InlineData(false, StudyAttachmentPublicationStatus.Published, false, false)] // invisible -> hidden
    public void AttachmentVisibility_FollowsPublicationRule(
        bool visible, StudyAttachmentPublicationStatus status, bool requiresPdf, bool expected)
    {
        Assert.Equal(expected, StudyAttachmentPublicationRules.IsPubliclyVisible(visible, status, requiresPdf));
    }

    // ---------- Portal upload validation ----------

    [Fact]
    public void UploadGuard_AllowsPdfImagePptZip()
    {
        var opt = new PortalUploadOptions();
        Assert.True(PortalUploadGuard.ValidateDocument(new FakeBrowserFile("a.pdf", "application/pdf", 1024), opt).Ok);
        Assert.True(PortalUploadGuard.ValidateDocument(new FakeBrowserFile("a.png", "image/png", 1024), opt).Ok);
        Assert.True(PortalUploadGuard.ValidateDocument(new FakeBrowserFile("a.pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation", 1024), opt).Ok);
        Assert.True(PortalUploadGuard.ValidateDocument(new FakeBrowserFile("a.zip", "application/zip", 1024), opt).Ok);
    }

    [Fact]
    public void UploadGuard_RejectsUnsupportedType()
    {
        var opt = new PortalUploadOptions();
        var (ok, error) = PortalUploadGuard.ValidateDocument(
            new FakeBrowserFile("a.exe", "application/x-msdownload", 1024), opt);
        Assert.False(ok);
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Fact]
    public void UploadGuard_RejectsOversizedDocument()
    {
        var opt = new PortalUploadOptions();
        var (ok, _) = PortalUploadGuard.ValidateDocument(
            new FakeBrowserFile("big.pdf", "application/pdf", opt.MaxDocumentBytes + 1), opt);
        Assert.False(ok);
    }

    [Fact]
    public void UploadGuard_RejectsOversizedImage()
    {
        var opt = new PortalUploadOptions();
        var (ok, _) = PortalUploadGuard.ValidateImage(
            new FakeBrowserFile("big.png", "image/png", opt.MaxImageBytes + 1), opt);
        Assert.False(ok);
    }

    // ---------- Approved + visible location / ore-grade filtering (EF InMemory) ----------

    [Fact]
    public async Task GetMineralTreeForLang_ReturnsOnlyApprovedVisibleLocationsAndOreGrades()
    {
        var options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseInMemoryDatabase($"minerals-{Guid.NewGuid()}")
            .Options;

        int mineralId;
        using (var ctx = new ApplicationContext(options))
        {
            var mineral = new Mineral
            {
                Name = "اختبار",
                NameEn = "Test",
                Description = "وصف",
                DescriptionEn = "desc",
                MineralsImage = "x.jpg",
                Approved = true,
                Visible = true,
                Locations = new List<MineralLocation>
                {
                    new() { LocationDescriptionEn = "shown-loc", Approved = true,  Visible = true },
                    new() { LocationDescriptionEn = "hidden-unapproved", Approved = false, Visible = true },
                    new() { LocationDescriptionEn = "hidden-invisible", Approved = true, Visible = false },
                },
                OreGrades = new List<MineralOreGrade>
                {
                    new() { OreGrade = "shown-grade", Unit = "%", Approved = true, Visible = true },
                    new() { OreGrade = "hidden-unapproved", Unit = "%", Approved = false, Visible = true },
                    new() { OreGrade = "hidden-invisible", Unit = "%", Approved = true, Visible = false },
                }
            };
            ctx.Minerals.Add(mineral);
            await ctx.SaveChangesAsync();
            mineralId = mineral.Id;
        }

        using (var ctx = new ApplicationContext(options))
        {
            var repo = new MineralsRepository(ctx);
            var dto = await repo.GetMineralTreeForLang(mineralId, "en");

            Assert.NotNull(dto);
            Assert.Single(dto.Locations);
            Assert.Equal("shown-loc", dto.Locations[0].LocationDescription);
            Assert.Single(dto.OreGrades);
            Assert.Equal("shown-grade", dto.OreGrades[0].OreGrade);
            Assert.Equal("Test", dto.Name); // English projection
        }
    }

    private sealed class FakeBrowserFile : IBrowserFile
    {
        public FakeBrowserFile(string name, string contentType, long size)
        {
            Name = name;
            ContentType = contentType;
            Size = size;
        }

        public string Name { get; }
        public DateTimeOffset LastModified { get; } = DateTimeOffset.UtcNow;
        public long Size { get; }
        public string ContentType { get; }
        public Stream OpenReadStream(long maxAllowedSize = 512000, CancellationToken cancellationToken = default)
            => new MemoryStream(new byte[Math.Min(Size, 1)]);
    }
}
