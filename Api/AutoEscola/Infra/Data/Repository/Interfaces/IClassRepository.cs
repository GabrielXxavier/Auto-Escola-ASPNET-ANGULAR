using AutoEscola.Domain.Entities;

namespace AutoEscola.Infra.Data.Repository.Interfaces
{
    public interface IClassRepository
    {
        Task<List<ClassDriving>> GetAll();

        Task<ClassDriving> GetForClassId(Guid classId);

        Task<List<ClassStudent>> GetAllStudentsInClass(Guid classId);

        Task<ClassStudent> GetStudentInClass(Guid classStudentId);

        Task<List<ClassTeacher>> GetAllTeachersInClass(Guid classId);

        Task<ClassTeacher> GetTeacherInClass(Guid classTeacherId);

        Task<ClassDriving> Add(ClassDriving Class);

        Task<ClassStudent> AddStudentToClass(ClassStudent classStudent);

        Task<ClassTeacher> AddTeacherToClass(ClassTeacher classTeacher);

        Task<ClassDriving> Update(ClassDriving Class);

        Task<ClassDriving> Delete(Guid id);

        Task<ClassStudent> DeleteStudentToClass(ClassStudent classStudent);

        Task<ClassTeacher> DeleteTeacherToClass(ClassTeacher classTeacher);

    }
}
