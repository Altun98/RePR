using cf.Application.DTOs.UserDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Validators.User
{
    public class RegisterUserValidation : AbstractValidator<RegisterDto>
    {
        public RegisterUserValidation()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email bos ola bilmez");


            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Email bos ola bilmez")
                .MinimumLength(6)
                .WithMessage("minimum 6 sinvol olmalidir ");
                //.Matches(@"^(?=.*[a-z])(?=.[A-Z])(?=.\d)[a-zA-Z]\d]{6,}$")
                //.WithMessage("sifre en az bir sinvol bir reqem bir  kicik herifden ibaret olamalidir");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Email bos ola bilmez");

        }
    }
}
