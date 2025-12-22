using AutoEscola.Domain.Entities;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoEscola.Infra.Data.Repository.Interfaces
{
    public class ClassRepository : IClassRepository
    {
        private readonly AutoEscolaContext _context;

        public ClassRepository(AutoEscolaContext context)
        {
            _context = context;
        }

        public async Task<ClassDriving> Add(ClassDriving Class)
        {
            _context.Classes.Add(Class);
            await _context.SaveChangesAsync();
            return Class;
        }

        public async Task<ClassStudent> AddStudentToClass(ClassStudent classStudent)
        {
            _context.ClassStudents.Add(classStudent);
            await _context.SaveChangesAsync();
            return classStudent;
        }

        public async Task<ClassTeacher> AddTeacherToClass(ClassTeacher classTeacher)
        {
            _context.ClassTeachers.Add(classTeacher);
            await _context.SaveChangesAsync();
            return classTeacher;
        }

        public async Task<ClassDriving> Delete(Guid id)
        { 
            var @class = await GetForClassId(id);
            @class.IsDeleted = true;
            await _context.SaveChangesAsync();
            return @class;
        }
        public async Task<ClassStudent> DeleteStudentToClass(ClassStudent classStudent)
        {
            var returnedClassStudent = await this.GetStudentInClass(classStudent.UserId) ;
            classStudent.IsDeleted = true;
            await _context.SaveChangesAsync();
            return classStudent;
        }

        public async Task<ClassTeacher> DeleteTeacherToClass(ClassTeacher classTeacher)
        {
            ClassTeacher returnedClassTeacher = await this.GetTeacherInClass(classTeacher.UserId);
            classTeacher.IsDeleted = true;
            await _context.SaveChangesAsync();
            return classTeacher;
        }

        public async Task<List<ClassDriving>> GetAll()
        {
            return await _context.Classes.Where(c => c.IsDeleted != true).ToListAsync();
        }

        public async Task<ClassDriving> GetForClassId(Guid classId)
        {
            return await _context.Classes.Where(d => d.Id == classId).FirstOrDefaultAsync();
        }

        public async Task<List<ClassStudent>> GetAllStudentsInClass(Guid classId)
        {
            return await _context.ClassStudents.Where(c => c.ClassId == classId && c.IsDeleted != true).ToListAsync();
        }

        public async Task<ClassStudent> GetStudentInClass(Guid classStudentId)
        {
            return await _context.ClassStudents.Where(c => c.UserId == classStudentId && c.IsDeleted != true).FirstOrDefaultAsync();
        }


        public async Task<List<ClassTeacher>> GetAllTeachersInClass(Guid classId)
        {
            return await _context.ClassTeachers.Where(c => c.ClassId == classId && c.IsDeleted != true).ToListAsync();
        }

        public async Task<ClassTeacher> GetTeacherInClass(Guid classTeacherId)
        {
            return await _context.ClassTeachers.Where(c => c.UserId == classTeacherId && c.IsDeleted != true).FirstOrDefaultAsync();
        }


        public Task<ClassDriving> Update(ClassDriving Class)
        {
            throw new NotImplementedException();
        }

    }
}
