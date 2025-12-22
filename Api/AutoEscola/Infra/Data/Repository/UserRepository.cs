using AutoEscola.Infra.Data.Context;
using AutoEscola.Domain.Models;
using Microsoft.EntityFrameworkCore;
using AutoEscola.Infra.Data.Repository.Interfaces;

namespace AutoEscola.Infra.Data.Repository 
{
    public class UserRepository : IUserRepository
    {
        private readonly AutoEscolaContext _context;

        public UserRepository(AutoEscolaContext context)
        {
            _context = context;
        }
        public async Task<User> Add(User user)
        {
            _context.User.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> Delete(Guid id)
        {
            var user = await GetForId(id);
            user.IsDeleted = true;
            await _context.SaveChangesAsync(); 
            return user;
        }

        public async Task<List<User>> GetAll()
        {
            return await _context.User.Where(u=> u.IsDeleted == false ).ToListAsync();
        }

        public async Task<User> GetForId(Guid id)
        {
            return await _context.User.Where(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task<User> GetForEmail(string email)
        {
            return await _context.User.Where(u => u.Email == email).FirstOrDefaultAsync();
        }
        public async Task<User> GetForCpf(string cpf)
        {
            return await _context.User.Where(u => u.Cpf == cpf).FirstOrDefaultAsync();
        }
        public async Task<User> Update(User user)
        {

            var response = await GetForId(user.Id);

            response.Name = user.Name ?? response.Name;
            response.Email = user.Email ?? response.Email;
            response.Phone = user.Phone ?? response.Phone;
            response.Role = user.Role ?? response.Role;
            response.Password = user.Password ?? response.Password;


            _context.User.Entry(response).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return response;

        }

        public async Task<string> GetUserRole(Guid id)
        {
           return await _context.User.Select(u => u.Role).FirstOrDefaultAsync();
        }

        public async Task<List<User>> GetAllTeachers()
        {
            return await _context.User.Where(u => u.Role == "Teacher" && u.IsDeleted != true).ToListAsync();
        }

        public async Task<List<User>> GetAllStudents()
        {
            return await _context.User.Where(u => u.Role == "Student" && u.IsDeleted != true).ToListAsync();
        }

        public async Task<ResponseOffSetPaginator<User>> GetStudentsByLicenseCategoryPaged(int page, int limit, string driverLicenseCategory)
        {
            var totalStudentsCount = await _context.User

                .Where(
                    u => (u.Role == "Student" || u.Role == "Admin") && 
                    u.IsDeleted != true &&
                    u.Enrolleds.Any(e => e.DriverLincenseID == driverLicenseCategory)
                )
                .CountAsync();

            var students = await _context.User
                .Where(
                    u => (u.Role == "Student" || u.Role == "Admin") &&
                    u.IsDeleted != true &&
                    u.Enrolleds.Any(e => e.DriverLincenseID == driverLicenseCategory)
                )
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync();

            return new ResponseOffSetPaginator<User>
            {
                TotalItemsCount = totalStudentsCount,
                Data = students

            };
        }

        public async Task<ResponseOffSetPaginator<User>> GetTeachersByLicenseCategoryPaged(int page, int limit, string driverLinceseCategory)
        {
            var totalTeachersCount = await _context.User
                .Where(u => u.Role == "Teacher" && u.IsDeleted != true)
                .CountAsync();

            var teachers = await _context.User
                .Where(u => u.Role == "Teacher" && u.IsDeleted != true)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync();

            return new ResponseOffSetPaginator<User>
            {
                TotalItemsCount = totalTeachersCount,
                Data = teachers

            };
        }

        public async Task<List<User>> GetStudentsByEmailCpfNameWithCategory(string searchTerm, string driverLicenseCategory)
        {
            List<User> students = await _context.User
                .Where(
                    u => (u.Role == "Student" || u.Role == "Admin") &&
                    (EF.Functions.ILike(u.Cpf, $"%{searchTerm}%") || EF.Functions.ILike(u.Name, $"%{searchTerm}%") || EF.Functions.ILike(u.Email, $"%{searchTerm}%")) &&
                    u.Enrolleds.Any(e => e.DriverLincenseID == driverLicenseCategory) &&
                    u.IsDeleted != true
                )
                .Take(6)
                .ToListAsync();

            return students;
        }

        public async Task<List<User>> GetTeachersByEmailCpfNameWithCategory(string searchTerm, string driverLicenseCategory)
        {
            List<User> teachers = await _context.User
              .Where(
                  u => (u.Role == "Teacher" || u.Role == "Admin") &&
                  (EF.Functions.ILike(u.Cpf, $"%{searchTerm}%") || EF.Functions.ILike(u.Name, $"%{searchTerm}%") || EF.Functions.ILike(u.Email, $"%{searchTerm}%")) &&
                   u.Enrolleds.Any(e => e.DriverLincenseID == driverLicenseCategory) &&
                  u.IsDeleted != true
              )
              .Take(6)
              .ToListAsync();

            return teachers;
        }

        public async Task<ResponseOffSetPaginator<User>> GetStudentsTeachersPaged(int page, int limit)
        {
            var totalStudentsCount = await _context.User

                .Where(
                    u => (u.Role == "Student" || u.Role == "Teacher" || u.Role == "Admin") &&
                    u.IsDeleted != true 
                )
                .CountAsync();

            var students = await _context.User
                .Where(
                    u => (u.Role == "Student" || u.Role == "Teacher" || u.Role == "Admin") &&
                    u.IsDeleted != true 
                )
                .Skip(page)
                .Take(limit)
                .ToListAsync();

            return new ResponseOffSetPaginator<User>
            {
                TotalItemsCount = totalStudentsCount,
                Data = students

            };
        }

        public async Task<List<User>> GetStudentsTeachersByEmailCpfName(string searchTerm)
        {
            List<User> teachers = await _context.User
             .Where(
                 u => (u.Role == "Student" || u.Role == "Teacher" || u.Role == "Admin") &&
                 (EF.Functions.ILike(u.Cpf, $"%{searchTerm}%") || EF.Functions.ILike(u.Name, $"%{searchTerm}%") || EF.Functions.ILike(u.Email, $"%{searchTerm}%")) &&
                 u.IsDeleted != true
             )
             .Take(6)
             .ToListAsync();

            return teachers;
        }

        
    }
}
