using AutoEscola.Application.Dtos;
using AutoEscola.Application.Dtos.Student;
using AutoEscola.Application.Services.Dtos;
using AutoEscola.Domain.Models;

namespace AutoEscola.Application.Interfaces
{
    public interface IUser
    {
        Task<ResponseModel<List<UserResponseDTO>>> GetAllUsers();
        Task<ResponseModel<UserResponseDTO>> GetForId(Guid id);
        Task<ResponseModel<UserResponseDTO>> CreateUser(UserCreateDTO user);
        Task<ResponseModel<UserResponseDTO>> UpdateUser(UserUpdateDTO user);
        Task<ResponseModel<UserResponseDTO>> DeleteUser(Guid id);
    }
}
