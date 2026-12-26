using MiningObservatory.DAL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.DAL.Entities
{
    public class Study: AuditableEntity
    {
        public string StudyName { set; get; }
        public string StudyNameEn { set; get; }
        public string  Body { set; get; }
        public string  BodyEn { set; get; }
        public string  ImagePath { set; get; }
        public string  CoverImagePath { set; get; }
        public DateTime PublishDate { get; set; } // Start date of the study
        public bool IsActive { get; set; } // Indicates if the study is currently active
        public ICollection<Graph>? Graphs { get; set; } = new List<Graph>();
        public StudyCategory Category { get; set; }
        public int CategoryId { get; set; }
        public List<StudyAttachment> Attachments { get; set; } = new List<StudyAttachment>();

    }
}
