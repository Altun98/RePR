using cf.Application.DTOs.ReviewDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Validators.Review
{
    public class AddReviewValidator : AbstractValidator<CreateReviewDto>
    {
        public AddReviewValidator()
        {
            RuleFor(x => x.Rating).InclusiveBetween(1, 5).WithMessage("1-5 araliqinda qiymet vere bilersiniz");
        }
    }
}
