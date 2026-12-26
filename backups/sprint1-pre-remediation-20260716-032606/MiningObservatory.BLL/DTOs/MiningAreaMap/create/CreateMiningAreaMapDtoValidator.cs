using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace MiningObservatory.BLL.DTOs.MiningAreaMap.create
{
    public class CreateMiningAreaMapDtoValidator : AbstractValidator<CreateMiningAreaMapDto>
    {
        public CreateMiningAreaMapDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("العنوان مطلوب")
                .MaximumLength(250).WithMessage("يجب ألا يتجاوز العنوان ٢٥٠ حرفًا");

            RuleFor(x => x.SubTitle)
                .NotEmpty().WithMessage("العنوان الفرعي مطلوب")
                .MaximumLength(150).WithMessage("يجب ألا يتجاوز العنوان الفرعي ١٥٠ حرفًا");

            RuleFor(x => x.TitleEn)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(250).WithMessage("Title must not exceed 250 characters");

            RuleFor(x => x.SubTitleEn)
                .NotEmpty().WithMessage("Sub-title is required")
                .MaximumLength(150).WithMessage("Sub-title must not exceed 150 characters");

            RuleFor(x => x.Description)
                .MaximumLength(2000).WithMessage("يجب ألا يتجاوز الوصف ٢٠٠٠ حرفًا");

            RuleFor(x => x.Image)
                .NotNull().WithMessage("الصورة مطلوبة")
                .Must(file => file.Length > 0).WithMessage("لا يمكن رفع ملف فارغ")
                .Must(file => IsImage(file)).WithMessage("صيغة الصورة غير صحيحة");
        }

        private bool IsImage(IFormFile file)
        {
            var allowedContentTypes = new[]
            {
        "image/jpeg",
        "image/png",
        "image/jpg",
        "image/gif",
        "image/bmp",
        "image/webp",
        "image/tiff",
        "image/svg+xml"
    };

            return allowedContentTypes.Contains(file.ContentType);
        }

    }
}
