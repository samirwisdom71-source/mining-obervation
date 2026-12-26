using FluentValidation;
using MiningObservatory.BLL.DTOs.Minerals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Validators.Minerals
{
    public class MineralsPropertyValidator : AbstractValidator<MineralsProprtyDto>
    {

        public MineralsPropertyValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("عنوان الخاصية مطلوب.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("وصف الخاصية مطلوب.");
        }
    }
}
