using FluentValidation;
using Microsoft.AspNetCore.Http;
using MiningObservatory.BLL.DTOs.Minerals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Validators.Minerals
{
    public class IndustryValidator : AbstractValidator<MineralsIndustriesDto>
    {
        public IndustryValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("العنوان مطلوب.");

            RuleFor(x => x.IndustryImage)
                .NotNull().WithMessage("صورة الصناعة مطلوبة.")
                .Must(BeAValidSize).WithMessage("يجب أن يكون حجم الصورة أقل من 5 ميجابايت.");
        }
        private bool BeAValidSize(IFormFile file)
        {
            const long maxFileSize = 5 * 1024 * 1024; // 5 MB
            return file == null || file.Length <= maxFileSize;
        }
    }
}
