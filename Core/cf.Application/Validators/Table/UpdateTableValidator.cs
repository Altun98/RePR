using cf.Application.DTOs.TableDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Validators.Table
{
    public class UpdateTableValidator : AbstractValidator<UpdateTableDto>
    {
        public UpdateTableValidator()
        {
            RuleFor(x => x.Id).NotEmpty().GreaterThan(0).WithMessage("Id 0 dan kicik ve ya bos ola bilmez");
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
