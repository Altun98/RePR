using cf.Application.DTOs.CategoryDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Validators.Category
{
    public class AddCategoryValidator : AbstractValidator<CreateCategoryDto>
    {
        public AddCategoryValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Kategori adı boş ola bilməz")
            .Length(3, 99).WithMessage("Minimum 3 maksimum isə 99 simvol olmalıdır")
             .Matches("^[a-zA-ZçÇəƏşŞöÖüÜıİğĞ ]+$").WithMessage("Ad yalnız hərflərdən ibarət olmalıdır");             
        }
    }
}
