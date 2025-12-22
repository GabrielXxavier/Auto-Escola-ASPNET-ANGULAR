using AutoEscola.Application.Dtos.Class;
using AutoEscola.Domain.Entities;

namespace AutoEscola.Application.Interfaces
{
    public interface IClass
    {
        Task<ResponseClassDto> AddClass(CreateClassDto createClassDto);


        Task<ResponseClassEntitysDto> AddStudentToClass(CreateClassStudentDto createClassStudentDto);

        Task<ResponseClassEntitysDto> AddTeacherToClass(CreateClassTeacherDto createClassTeacherDto);

        Task<List<ResponseClassEntitysDto>> GetAllStudentsInClass(Guid id);

        Task<List<ResponseClassEntitysDto>> GetAllTeachersInClass(Guid id);

        Task<List<ResponseClassDto>> GetAllClasses();

        Task DeleteClass(Guid id);
        Task<ResponseClassEntitysDto> RemoveStudentToClass(DeleteClassEntityDto deleteClassEntityDto);

        Task<ResponseClassEntitysDto> RemoveTeacherToClass(DeleteClassEntityDto eleteClassEntityDto);

    }

}
