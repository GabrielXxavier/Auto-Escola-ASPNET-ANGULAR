using AutoEscola.Application.Dtos;
using AutoEscola.Application.Dtos.Paginator;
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

        Task<ResponseModel<List<UserResponseDTO>>> GetAllTeachers();

        Task<ResponseOffSetPaginatorDto<UserResponseDTO>> GetTeachersPaged(int offset, int limit, string driverLicenseCategory);

        Task<ResponseModel<List<UserResponseDTO>>> GetAllStudents();

        Task<ResponseOffSetPaginatorDto<UserResponseDTO>> GetStudentsPaged(int offset, int limit, string driverLicenseCategory);

        Task<List<UserResponseDTO>> SearchStudentsByEmailCpfName(string searchTerm, string driverLicenseCategory);

        Task<List<UserResponseDTO>> SearchTeachersByEmailCpfName(string searchTerm, string driverLicenseCategory);

        Task<List<UserResponseDTO>> SearchTeachersAndStudentsByEmailCpfName(string searchTerm);

        Task<ResponseOffSetPaginatorDto<UserResponseDTO>> GetTeachersAndStudentsPaged(int offset, int limit);


    }
}
