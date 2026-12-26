using MiningObservatory.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.Study
{
    public class StudyResponseDTO
    {
        public int Id { set; get; }
        public string StudyName { set; get; }
        public string StudyNameEn { set; get; }
        public string Body { set; get; }
        public string BodyEn { set; get; }
        public DateTime PublishDate { get; set; }
        public bool IsActive { get; set; }
        public string ImagePath { set; get; }
        public string? CoverImagePath { set; get; }
        public bool IsApproved { get; set; }
        public StudyCategoryListDto Category { get; set; }
        public int CategoryId { get; set; }
        public List<StudyAttachmentUIDto> Attachments { get; set; } = new();
    }
    public class StudyResponseDTOUI
    {
        public int Id { set; get; }
        public string StudyName { set; get; }
        public string Body { set; get; }
        public DateTime PublishDate { get; set; }
        public bool IsActive { get; set; }
        public string ImagePath { set; get; }
        public string? CoverImagePath { set; get; }
        public bool IsApproved { get; set; }
        public StudyCategoryListDto Category { get; set; }
        public int CategoryId { get; set; }

        public List<StudyAttachmentUIDto> Attachments { get; set; } = new();

    }
    public class StudyAttachmentUIDto
    {
        public int Id { set; get; } 
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string Description { get; set; }
        public string? ContentType { get; set; }
        public long? FileSizeBytes { get; set; }
        public StudyAttachmentPublicationStatus PublicationStatus { get; set; }
        public bool Visible { get; set; } = true;
        public bool RequiresPdfConversion { get; set; }
        public string? PublishedPdfPath { get; set; }
    }

}
