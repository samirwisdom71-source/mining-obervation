using Microsoft.EntityFrameworkCore;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;

namespace MiningObservatory.TEST
{
    /// <summary>
    /// Solution smoke tests. Replaces the previous placeholder that misused
    /// NUnit.Framework.Assert.Equals (object identity check, not an assertion).
    /// These verify real, stable assembly conditions rather than trivial constants.
    /// </summary>
    public class SolutionSmokeTests
    {
        [Test]
        public void DataAccessAssembly_ExposesApplicationContext_AsDbContext()
        {
            Assert.That(typeof(ApplicationContext).IsSubclassOf(typeof(DbContext)), Is.True,
                "ApplicationContext must derive from EF Core DbContext.");
        }

        [Test]
        public void Sprint2_MineralEntities_ArePresentInDalAssembly()
        {
            var dalAssembly = typeof(ApplicationContext).Assembly;

            Assert.Multiple(() =>
            {
                Assert.That(dalAssembly.GetType(typeof(MineralImage).FullName!), Is.Not.Null,
                    "MineralImage entity must exist.");
                Assert.That(dalAssembly.GetType(typeof(MineralLocation).FullName!), Is.Not.Null,
                    "MineralLocation entity must exist.");
                Assert.That(dalAssembly.GetType(typeof(MineralOreGrade).FullName!), Is.Not.Null,
                    "MineralOreGrade entity must exist.");
            });
        }

        [Test]
        public void Sprint2_StudyAttachment_HasPdfWorkflowFields()
        {
            var t = typeof(StudyAttachment);

            Assert.Multiple(() =>
            {
                Assert.That(t.GetProperty("PublicationStatus"), Is.Not.Null);
                Assert.That(t.GetProperty("RequiresPdfConversion"), Is.Not.Null);
                Assert.That(t.GetProperty("PublishedPdfPath"), Is.Not.Null);
                Assert.That(t.GetProperty("ContentType"), Is.Not.Null);
            });
        }

        [Test]
        public void Sprint2_Mineral_HasApprovalAndVisibilityFields()
        {
            var t = typeof(Mineral);

            Assert.Multiple(() =>
            {
                Assert.That(t.GetProperty("Approved"), Is.Not.Null);
                Assert.That(t.GetProperty("Visible"), Is.Not.Null);
                Assert.That(t.GetProperty("GeologicalDescriptionAr"), Is.Not.Null);
                Assert.That(t.GetProperty("GeologicalDescriptionEn"), Is.Not.Null);
            });
        }
    }
}
