using cf.Application.DTOs.CategoryDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Validators.Category
{
    public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryValidator()
        {
            RuleFor(x => x.Id).NotEmpty().GreaterThan(0).WithMessage("ID 0 dan böyük ");
            RuleFor(x => x.Name)
           .NotEmpty().WithMessage("Kategori adı boş ola bilməz")
           .Length(3, 99).WithMessage("Minimum 3 maksimum isə 99 simvol olmalıdır")
            .Matches("^[a-zA-ZçÇəƏşŞöÖüÜıİğĞ ]+$").WithMessage("Ad yalnız hərflərdən ibarət olmalıdır");
        }
    }
}
