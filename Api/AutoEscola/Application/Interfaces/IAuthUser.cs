using AutoEscola.Application.Dtos;
using AutoEscola.Domain.Models;

namespace AutoEscola.Application.Interfaces
{
    public interface IAuthUser
    {
        public Task<ResponseModel<string>>Login(AuthUserLoginDto authLoginDto);

        public string GenerateToken(User user);
    }
}
