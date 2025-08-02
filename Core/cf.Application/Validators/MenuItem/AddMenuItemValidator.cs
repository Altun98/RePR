using cf.Application.DTOs.MenuItemDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Validators.MenuItem
{
    public class AddMenuItemValidator : AbstractValidator<CreateMenuItemDto>
    {
        public AddMenuItemValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Menu Item adi bos ola bilmez")
                .Length(2, 50).WithMessage("min 2 max 50 ola biler");
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Bos ola bilmez")
                .Length(5, 500).WithMessage("min5 max 500 ola biler");
            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("qiymet 0 dan boyuk olmalidir")
                .NotEmpty().WithMessage("Bos ola bilmez");
        }
    }
}
