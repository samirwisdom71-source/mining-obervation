using Microsoft.AspNetCore.Http;
using MiningObservatory.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.DTOs.Study
{
    public class StudyCategoryDto
    {
        public int id { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public string Description { get; set; }
        public string DescriptionEn { get; set; }
        public IFormFile Image { get; set; }
    } 
     public class StudyCategoryUpdateDto
    {
        public int id { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public string Description { get; set; }
        public string DescriptionEn { get; set; }
        public IFormFile? Image { get; set; }
    } 
    
    
    
    
    public class StudyCategoryListDto
    {
        public int id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public String Image { get; set; }
    }
    public class StudyDto
    {
        public int id { get; set; }
        public string StudyName { set; get; }
        public string StudyNameEn { set; get; }
        public IFormFile? Image  { set; get; }
        public IFormFile? CoverImage { set; get; }
        public string? CoverImagePath { set; get; }
        public string? ImagePath  { set; get; }
        public string Body { set; get; }
        public string BodyEn { set; get; }
        public int CategoryId { set; get; }
        public DateTime PublishDate { get; set; }
        public bool IsActive { get; set; } = false;
        public List<StudyAttachmentDto> Attachments { get; set; }=new List<StudyAttachmentDto>();

    }

    public class StudyAttachmentDto
    {
        [Required]
        public IFormFile File { get; set; }

        [Required]
        public string Description { get; set; }
    }


    public class StudyUpdateDto
    {
        public int Id { get; set; }

        public string StudyName { get; set; }
        public string StudyNameEn { get; set; }

        public IFormFile? Image { get; set; }
        public string? ImagePath { get; set; }
        public IFormFile? CoverImage { set; get; }
        public string? CoverImagePath { set; get; }
        public string Body { get; set; }
        public string BodyEn { get; set; }

        public int CategoryId { get; set; }
        public DateTime PublishDate { get; set; }

        public bool IsActive { get; set; } = false;

        // ✅ قائمة المرفقات القديمة لتحديث وصفها فقط
        public List<ExistingAttachmentDto> ExistingAttachments { get; set; } = new();

        //جديد
        public List<StudyAttachmentDto> Attachments { get; set; } = new();

        // ✅ قائمة المرفقات التي يريد المستخدم حذفها
        public string? DeletedAttachmentIds { get; set; } = string.Empty;
    }

    public class ExistingAttachmentDto
    {
        public int Id { get; set; }
        public string Description { get; set; }
    }
    public class StudyUpdateAttachmentDto
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string Description { get; set; }
    }



}
