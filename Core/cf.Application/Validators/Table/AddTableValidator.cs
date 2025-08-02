using cf.Application.DTOs.TableDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Validators.Table
{
    public class AddTableValidator : AbstractValidator<CreateTableDto>
    {
        public AddTableValidator()
        {
            RuleFor(x => x.TableNumber)
                .NotEmpty()
                .WithMessage("bos ola bilmez")
                .GreaterThan(0)
                .WithMessage("0 dan boyuk olmalidir ");
            RuleFor(x => x.Capacity).NotEmpty().WithMessage("bos ola bilez")
                .GreaterThan(0).WithMessage("0 dan boyuk olmalidir tutum");
        }
    }
}
