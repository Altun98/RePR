using cf.Application.DTOs.OrderDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Validators.Order
{
    public class AddOrderValiadtor : AbstractValidator<CreateOrderDto>
    {
        public AddOrderValiadtor()
        {

            RuleFor(x => x.TableId)
                .GreaterThan(0)
                .WithMessage("masanin ID -si 0 ve ya menfi deyer ola bilmez");
        }
    }
}
