using FluentValidation;
using MiningObservatory.BLL.DTOs.Company;
using MiningObservatory.BLL.DTOs.Minerals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Validators.Company
{
    public class CreateCompanyProfileRequestValidator: AbstractValidator<CreateCompanyProfileRequest>
    {
        public CreateCompanyProfileRequestValidator()
        {
            RuleFor(x => x.CompanyName).NotEmpty().WithMessage("{PropertyName} مطلوب.");
            RuleFor(x => x.Email).NotEmpty().WithMessage("{PropertyName} مطلوب.");
            RuleFor(x => x.Password).NotEmpty().WithMessage("{PropertyName} مطلوب.");
        }
    }
}
