using AutoEscola.Application.Dtos.Class;
using AutoEscola.Application.Interfaces;
using AutoEscola.Domain.Entities;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Repository.Interfaces;
using System.Data;

namespace AutoEscola.Application.Services
{
    public class ClassServices : IClass
    {
        private readonly IClassRepository _classRepository;
        private readonly IUserRepository _userRepository;

        public ClassServices(IClassRepository classRepository, IUserRepository userRepository)
        {
            _classRepository = classRepository;
            _userRepository = userRepository;
        }

        public async Task<ResponseClassDto> AddClass(CreateClassDto createClassDto)
        {
            ClassDriving @class = new ClassDriving
            {

                Id = Guid.NewGuid(),
                ClassType = createClassDto.ClassType,
                InitialDate = DateTime.Now,
                Name = createClassDto.Name,
                IsDeleted = false,

            };

            ClassDriving createdClass = await _classRepository.Add(@class);

            ResponseClassDto classResponse = new ResponseClassDto
            {
                Id = createdClass.Id,
                InitialDate = createdClass.InitialDate,
                CompletionDate = createdClass.CompletionDate,
                Name = createClassDto.Name,
                ClassType = createdClass.ClassType,
                

            };

            return classResponse;
        }

        public async Task<ResponseClassEntitysDto> AddStudentToClass(CreateClassStudentDto createClassStudentDto)
        {
            ClassStudent classStudent = new ClassStudent
            {
                Id = Guid.NewGuid(),
                UserId = createClassStudentDto.UserId,
                ClassId = createClassStudentDto.ClassId,
                IsDeleted = false,
                CreatedOn = DateTime.Now

            };

            ClassStudent createdClassStudent = await _classRepository.AddStudentToClass(classStudent);

            User user = await _userRepository.GetForId(createClassStudentDto.UserId);

            ResponseClassEntitysDto responseClassEntitysDto = new ResponseClassEntitysDto
            {
                Cpf = user.Cpf,
                Email = user.Email,
                Id = user.Id,
                Name = user.Name,
                Phone = user.Phone,
                Role = user.Role,
                CreatedOn = createdClassStudent.CreatedOn

            };

            return responseClassEntitysDto;
        }

        public async Task<ResponseClassEntitysDto> AddTeacherToClass(CreateClassTeacherDto createClassTeacherDto)
        {
            ClassTeacher classTeacher = new ClassTeacher
            {
                Id = Guid.NewGuid(),
                UserId = createClassTeacherDto.UserId,
                ClassId = createClassTeacherDto.ClassId,
                CreatedOn = DateTime.Now,
                IsDeleted = false,

            };

            ClassTeacher createdClassTeacher = await _classRepository.AddTeacherToClass(classTeacher);

            User user = await _userRepository.GetForId(createClassTeacherDto.UserId);

            ResponseClassEntitysDto responseClassEntitysDto = new ResponseClassEntitysDto
            {
                Cpf = user.Cpf,
                Email = user.Email,
                Id = user.Id,
                Name = user.Name,
                Phone = user.Phone,
                Role = user.Role

            };

            return responseClassEntitysDto;
        }

        public async Task<List<ResponseClassEntitysDto>> GetAllStudentsInClass(Guid id)
        {
            List<ClassStudent> classStudents = await _classRepository.GetAllStudentsInClass(id);

            if(classStudents != null)
            {
                List<ResponseClassEntitysDto> allResponseClassEntitysDto = new List<ResponseClassEntitysDto>();

                foreach (var classStudent in classStudents)
                {
                    User user = await _userRepository.GetForId(classStudent.UserId);

                    ResponseClassEntitysDto responseClassEntitysDto = new ResponseClassEntitysDto
                    {
                        Cpf = user.Cpf,
                        Email = user.Email,
                        Id = user.Id,
                        Name = user.Name,
                        Phone = user.Phone,
                        Role = user.Role
                    };

                    allResponseClassEntitysDto.Add(responseClassEntitysDto);
                }


                return allResponseClassEntitysDto;
            }

            throw new Exception("Usuários não encontrado");

        }

        public async Task<List<ResponseClassEntitysDto>> GetAllTeachersInClass(Guid id)
        {
            List<ClassTeacher> classTeachers = await _classRepository.GetAllTeachersInClass(id);

            List<ResponseClassEntitysDto> allResponseClassEntitysDto = new List<ResponseClassEntitysDto>();

            foreach (var classStudent in classTeachers)
            {
                User user = await _userRepository.GetForId(classStudent.UserId);

                ResponseClassEntitysDto responseClassEntitysDto = new ResponseClassEntitysDto
                {
                    Cpf = user.Cpf,
                    Email = user.Email,
                    Id = user.Id,
                    Name = user.Name,
                    Phone = user.Phone,
                    Role = user.Role
                };

                allResponseClassEntitysDto.Add(responseClassEntitysDto);
            }

            return allResponseClassEntitysDto;
        }

        public async Task<List<ResponseClassDto>> GetAllClasses()
        {
            List<ClassDriving> classesDriving =  await _classRepository.GetAll();

            List<ResponseClassDto> classesResponse = [];

            foreach (var classDriving in classesDriving)
            {

                ResponseClassDto classResponse = new ResponseClassDto
                {
                    Id = classDriving.Id,
                    InitialDate = classDriving.InitialDate,
                    CompletionDate = classDriving.CompletionDate,
                    Name = classDriving.Name,
                    ClassType = classDriving.ClassType

                };

                classesResponse.Add(classResponse);
            }

            return classesResponse;
        }

        public async Task DeleteClass(Guid id)
        {
            await _classRepository.Delete(id);
        }
        public async Task<ResponseClassEntitysDto> RemoveStudentToClass(DeleteClassEntityDto deleteClassEntityDto)
        {
            ClassStudent classStudent = await _classRepository.GetStudentInClass(deleteClassEntityDto.UserId);

            ClassStudent deletedClassStudent  = await _classRepository.DeleteStudentToClass(classStudent);

            if(deletedClassStudent != null)
            {
                User user = await _userRepository.GetForId(classStudent.UserId);

                ResponseClassEntitysDto responseClassEntitysDto = new ResponseClassEntitysDto
                {
                    Cpf = user.Cpf,
                    Email = user.Email,
                    Id = user.Id,
                    Name = user.Name,
                    Phone = user.Phone,
                    Role = user.Role
                };

                return responseClassEntitysDto;
            }

            throw new Exception("Usuário não encontrado");

        }

        public async Task<ResponseClassEntitysDto> RemoveTeacherToClass(DeleteClassEntityDto deleteClassEntityDto)
        {

            ClassTeacher classTeacher = await _classRepository.GetTeacherInClass(deleteClassEntityDto.UserId);

            ClassTeacher deletedClassTeacher = await _classRepository.DeleteTeacherToClass(classTeacher);

            User user = await _userRepository.GetForId(deletedClassTeacher.UserId);

            ResponseClassEntitysDto responseClassEntitysDto = new ResponseClassEntitysDto
            {
                Cpf = user.Cpf,
                Email = user.Email,
                Id = user.Id,
                Name = user.Name,
                Phone = user.Phone,
                Role = user.Role
            };

            return responseClassEntitysDto;
        }

    }
}
