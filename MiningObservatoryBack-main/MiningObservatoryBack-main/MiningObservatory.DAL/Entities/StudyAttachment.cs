using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public enum StudyAttachmentPublicationStatus
    {
        Draft = 0,
        AwaitingPdf = 1,
        ReadyForPublication = 2,
        Published = 3
    }

    public class StudyAttachment: AuditableEntity
    {
        public int Id { get; set; }

        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string Description { get; set; }
        public string? ContentType { get; set; }
        public long? FileSizeBytes { get; set; }
        public StudyAttachmentPublicationStatus PublicationStatus { get; set; } = StudyAttachmentPublicationStatus.Draft;
        public bool Visible { get; set; } = true;
        public bool RequiresPdfConversion { get; set; }
        public string? PublishedPdfPath { get; set; }

        // Foreign key reference to Study
        public int StudyId { get; set; }

        // Optional navigation property (recommended to REMOVE if you want to avoid cycles)
        // public Study Study { get; set; } // ❌ Comment or remove to avoid circular references
    }

}
