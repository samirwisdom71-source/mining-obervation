using FluentValidation;
using Microsoft.AspNetCore.Http;
using MiningObservatory.BLL.DTOs.Minerals;
using MiningObservatory.BLL.DTOs.News;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Validators.Minerals
{
    public class AddMineralValidator : AbstractValidator<MineralsDto>
    {
        public AddMineralValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("{PropertyName} مطلوب.");
            RuleFor(x => x.MineralsImage).NotEmpty().WithMessage("{PropertyName} مطلوب.")
                .Must(BeAValidSize).WithMessage("يجب أن يكون حجم الصورة أقل من 5 ميجابايت.");

            RuleFor(x => x.Industries).NotEmpty().WithMessage("{PropertyName} مطلوب.")
                .Must(industries => industries != null && industries.Count > 0)
                .WithMessage("يجب أن يكون هناك صناعة واحدة على الأقل.")
                .ForEach(industry =>
                industry.SetValidator(new IndustryValidator()) // Apply IndustryValidator to each Industry
            );

            RuleFor(x => x.Properties).NotEmpty().WithMessage("{PropertyName} مطلوب.")
                .Must(Properties => Properties != null && Properties.Count > 0)
                .WithMessage("يجب أن يكون هناك خاصية واحدة على الأقل.").ForEach(properties => properties.SetValidator(new MineralsPropertyValidator())
               );
        }
        private bool BeAValidSize(IFormFile file)
        {
            const long maxFileSize = 5 * 1024 * 1024; // 5 MB
            return file == null || file.Length <= maxFileSize;
        }

    }
}
