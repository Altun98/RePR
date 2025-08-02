using cf.Application.DTOs.OrderItemDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Validators.OrderItem
{
    public class UpdateOrderItemValidator : AbstractValidator<UpdateOrderItemDto>
    {
        public UpdateOrderItemValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .GreaterThan(0)
                .WithMessage("Duzelis edilecek melumatin ID-si  0 ve ya menfi ola bilmez");

        

            RuleFor(x => x.MenuItemId).NotEmpty()
                .GreaterThan(0)
                .WithMessage("MenuItem ID-si  0 ve ya bos ola bilmez");

            RuleFor(x => x.Quantity)
                .NotEmpty()
                .GreaterThan(0)
                .WithMessage("sifaris sayi 0 dan boyuk olmalidir");

          
        }
    }
}
