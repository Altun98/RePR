using cf.Application.DTOs.OrderDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Validators.Order
{
    public class UpdateOrderValidator : AbstractValidator<UpdateOrderDto>
    {
        public UpdateOrderValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("ID 0 ve ) dan kicik ola bilmez ");

            

            RuleFor(x => x.TableId)
             .GreaterThan(0)
             .WithMessage("masanin ID -si 0 ve ya menfi deyer ola bilmez");

         
        }
    }
}
