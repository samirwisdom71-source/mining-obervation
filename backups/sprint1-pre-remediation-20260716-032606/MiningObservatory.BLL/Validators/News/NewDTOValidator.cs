using FluentValidation;
using MiningObservatory.BLL.DTOs.News;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Validators.News
{
    public class NewDTOValidator : AbstractValidator<AddNewsDto>
    {
        public NewDTOValidator()
        {
            RuleFor(x => x.Content).NotEmpty().WithMessage("{PropertyName} is required.");
            RuleFor(x => x.Title).NotEmpty().WithMessage("{PropertyName} is required.");
            RuleFor(x => x.Author).NotEmpty().WithMessage("{PropertyName} is required.");
            RuleFor(x => x.File).NotEmpty().WithMessage("{PropertyName} is required.");

        }
    }
}
