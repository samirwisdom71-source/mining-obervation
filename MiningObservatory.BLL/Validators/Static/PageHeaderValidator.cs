using FluentValidation;
using MiningObservatory.BLL.DTOs.News;
using MiningObservatory.BLL.DTOs.Static;
using MiningObservatory.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Validators.Static
{
    public class PageHeaderValidator : AbstractValidator<PageHeaderDto>
    {
        public PageHeaderValidator()
        {
            RuleFor(x => x.Content).NotEmpty().WithMessage("{propertyName} يرجي إدخال وصف الصفحة");
            RuleFor(x => x.Title).NotEmpty().WithMessage("{propertyName}  يرجي إدخال عنوان الصفحة");
            RuleFor(x => x.PageIdentifier).NotEmpty().WithMessage("{propertyName}  يرجي إدخال  معرف الصفحة");
        }
    }
}
