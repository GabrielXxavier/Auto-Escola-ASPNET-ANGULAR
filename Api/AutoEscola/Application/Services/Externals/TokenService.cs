
using AutoEscola.Application.Dtos;
using AutoEscola.Application.Interfaces;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Repository.Interfaces;
using AutoEscola.Models;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AutoEscola.Application.Services.Externals
{
    public class TokenService : IAuthUser
    {
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        public TokenService(IUserRepository userRepository, IConfiguration configuration) 
        {
            _configuration = configuration;
            _userRepository = userRepository;
        }

        public async Task<ResponseModel<string>> Login(AuthUserLoginDto AuthUserLoginDto)
        {
            var userDb = await _userRepository.GetForEmail(AuthUserLoginDto.Email);
            if (userDb == null)
            {
                return new ResponseModel<string>
                {
                    Message = "User not existent",
                    Status = false

                };
            }
            if (userDb.Password != AuthUserLoginDto.Password)
            {
                return new ResponseModel<string>
                {
                    Message = "User not existent",
                    Status = false

                };
            }
            ;
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("logitecredraagonacerfaleniphone12promax"));
            var issuer = "http://localhost:4200/auth";
            var audience = "gabrielzinhoDoGrau";
            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var tokenOptions = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: new[]
                {
                    new Claim(type: ClaimTypes.NameIdentifier, value: userDb.Id.ToString()),
                    new Claim(type: ClaimTypes.Role, value: userDb.Role.ToString()),
                    new Claim(type: ClaimTypes.Email, value: userDb.Email),
                    new Claim(type: ClaimTypes.Name, value: userDb.Name)
                },
                expires: DateTime.Now.AddDays(30),
                signingCredentials: signinCredentials
            );

            var token = this.GenerateToken(userDb);

            return new ResponseModel<string>
            {
                Data = token,
                Message = "authenticated",
                Status = true

            };
        }

        public string GenerateToken(User user)
        {
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("logitecredraagonacerfaleniphone12promax"));
            var issuer = "http://localhost:4200/auth";
            var audience = "gabrielzinhoDoGrau";
            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var tokenOptions = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: new[]
                {
                    new Claim(type: ClaimTypes.NameIdentifier, value: user.Id.ToString()),
                    new Claim(type: ClaimTypes.Role, value: user.Role.ToString()),
                    new Claim(type: ClaimTypes.Email, value: user.Email)
                },
                expires: DateTime.Now.AddDays(30),
                signingCredentials: signinCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        }
    }
}
