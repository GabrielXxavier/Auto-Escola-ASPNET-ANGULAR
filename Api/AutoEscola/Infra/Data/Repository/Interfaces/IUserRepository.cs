using AutoEscola.Domain.Models;

namespace AutoEscola.Infra.Data.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAll();

        Task<List<User>> GetAllTeachers();

        Task<ResponseOffSetPaginator<User>> GetTeachersByLicenseCategoryPaged(int offSet, int limit, string driverLicenseCategory);

        Task<List<User>> GetAllStudents();

        Task<ResponseOffSetPaginator<User>> GetStudentsByLicenseCategoryPaged(int offSet, int limit, string driverLicenseCategory);

        Task<User> GetForId(Guid id);

        Task<User> GetForEmail(string email);

        Task<User> GetForCpf(string cpf);

        Task<User> Add(User user);

        Task<User> Update(User user);

        Task<User> Delete(Guid id);

        Task<string> GetUserRole(Guid id);

        Task<List<User>> GetStudentsByEmailCpfNameWithCategory(string searchTerm, string driverLicenseCategory);

        Task<List<User>> GetTeachersByEmailCpfNameWithCategory(string searchTerm, string driverLicenseCategory);

        Task<List<User>> GetStudentsTeachersByEmailCpfName(string searchTerm);
        Task<ResponseOffSetPaginator<User>> GetStudentsTeachersPaged(int page, int limit);
    }
}

