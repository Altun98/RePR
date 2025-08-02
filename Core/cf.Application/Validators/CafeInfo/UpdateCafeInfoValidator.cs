using cf.Application.DTOs.CafeInfo;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Validators.CafeInfo
{
    public class UpdateCafeInfoValidator : AbstractValidator<UpdateCafeInfoDto>
    {
        public UpdateCafeInfoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .GreaterThan(0)
                .WithMessage("Cafenin id bos ve 0 dan kicik ola bilmez");

            RuleFor(x => x.Name)
                           .NotEmpty()
                           .Length(2)
                           .WithMessage("Kafenin adi bos ve 2 sinvoldan az ola bilmez");
        }
    }
}
