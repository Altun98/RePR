using cf.Application.DTOs.CafeInfo;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Validators.CafeInfo
{
    public class AddCafeInfoValidator : AbstractValidator<CreateCafeInfoDto>
    {
        public AddCafeInfoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()               
                .WithMessage("Kafenin adi bos bilmez");
        }
    }
}
