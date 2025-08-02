using cf.Application.DTOs.AuthDtos;
using cf.Application.DTOs.UserDtos;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace cf.Application.Halpers
{
    public class TokenHalpers
    {
        private readonly IConfiguration _configuration;
        public TokenHalpers(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string GeneratorToken(TokenDto dto)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creadentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            // burada istifadecinin melumatlarini alacaq

            var claims = new List<Claim>
            {
                new Claim("_e",dto.Email),
                new Claim("_u",dto.Id),
                new Claim("role",dto.Role),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),

            };
            var token = new JwtSecurityToken
                (
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: creadentials
                );

            var resultToken = new JwtSecurityTokenHandler().WriteToken(token);
            return resultToken;
        }
    }
}
