using AutoEscola.Application.Dtos;
using AutoEscola.Application.Dtos.Paginator;
using AutoEscola.Application.Dtos.Student;
using AutoEscola.Application.Interfaces;
using AutoEscola.Application.Services.Mapping;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Caching;
using AutoEscola.Infra.Data.Repository.Interfaces;
using AutoEscola.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AutoEscola.Application.Services
{
    public class UserServices : IUser
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapping;
        private readonly ICachingService _cache;

        public UserServices(IUserRepository repository, IMapper mappingProfile, ICachingService cache) 
        {
            _userRepository = repository;
            _mapping = mappingProfile;
            _cache = cache;
        }
        public async Task<ResponseModel<UserResponseDTO>> CreateUser(UserCreateDTO userCreateDTO)
        {

            var user = _mapping.Map<User>(userCreateDTO);

            var userRecuperated = await _userRepository.GetForEmail(userCreateDTO.Email);
            if (userRecuperated !=  null)
            {
                return new ResponseModel<UserResponseDTO>
                {
                    Message = "Email in use",
                    Status = false
                };
            }

            userRecuperated = await _userRepository.GetForCpf(userCreateDTO.Cpf);
            await _userRepository.Add(user);

            if (userRecuperated != null)
            {
                return new ResponseModel<UserResponseDTO>
                {
                    Message = "Cpf in use",
                    Status = false
                };
            }

            var userResponse = _mapping.Map<UserResponseDTO>(user);
            return new ResponseModel<UserResponseDTO>
            {
                Data = userResponse,
                Message = "user created sucess!!",
                Status = true
            };
             
        }

        public async Task<ResponseModel<UserResponseDTO>> DeleteUser(Guid id)
        {
            var user = await _userRepository.Delete(id);

            var studentReponse = _mapping.Map<UserResponseDTO>(user);
            return new ResponseModel<UserResponseDTO>
            {
                Data = studentReponse,
                Message = "user deleted with sucess!!",
                Status = true
            };
        }

        public async Task<ResponseModel<List<UserResponseDTO>>> GetAllUsers()
        {
            var users = await _userRepository.GetAll();
         

            var studentsResponse = _mapping.Map<List<UserResponseDTO>>(users);

            return new ResponseModel<List<UserResponseDTO>>
            {
                Data = studentsResponse,
                Message = "All users",
                Status = true
            };
        }

        public async Task<ResponseModel<UserResponseDTO>> GetForId(Guid id)
        {
            var user = await _userRepository.GetForId(id);

            var userResponse = _mapping.Map<UserResponseDTO>(user);

            return new ResponseModel<UserResponseDTO>
            {
                Data = userResponse,
                Message = "Get user",
                Status = true
            };

        }

        public async Task<ResponseModel<UserResponseDTO>> UpdateUser(UserUpdateDTO userUpdateDTO)
        {
            User user = _mapping.Map<User>(userUpdateDTO);

            user = await _userRepository.Update(user);

            if (userUpdateDTO.Role != null)
            {
                _cache.UpdateAsync(user.Id.ToString(), user.Role);
            }

            UserResponseDTO userReponse = _mapping.Map<UserResponseDTO>(user);

            return new ResponseModel<UserResponseDTO>
            {
                Data = userReponse,
                Message = "user updated",
                Status = true
            };

        }

        public async Task<ResponseModel<List<UserResponseDTO>>> GetAllTeachers()
        {
            List<User> allTeachers = await _userRepository.GetAllTeachers();

            var teachersResponse = _mapping.Map<List<UserResponseDTO>>(allTeachers);

            return new ResponseModel<List<UserResponseDTO>>
            {
                Data = teachersResponse,
                Message = "All teachers",
                Status = true
            };

        }

        public async Task<ResponseModel<List<UserResponseDTO>>> GetAllStudents()
        {
            List<User> allStudents = await _userRepository.GetAllStudents();

            var studentsResponse = this.ConvertListUsersToResponse(allStudents);

            return new ResponseModel<List<UserResponseDTO>>
            {
                Data = studentsResponse,
                Message = "All teachers",
                Status = true
            };

        }

        public async Task<ResponseOffSetPaginatorDto<UserResponseDTO>> GetTeachersPaged(int offset, int limit, string driverLicenseCategory)
        {
            ResponseOffSetPaginator<User> teachersPaged = await _userRepository.GetTeachersByLicenseCategoryPaged(offset, limit, driverLicenseCategory);

            return new ResponseOffSetPaginatorDto<UserResponseDTO>
            {
                Data = _mapping.Map<List<UserResponseDTO>>(teachersPaged.Data),
                TotalItems = teachersPaged.TotalItemsCount,
                PageNumber = (offset / limit) + 1,
                PageSize = limit,
                TotalPages = (int)Math.Ceiling((double)teachersPaged.TotalItemsCount / limit)

            };

        }

        public async Task<ResponseOffSetPaginatorDto<UserResponseDTO>> GetStudentsPaged(int offset, int limit, string driverLicenseCategory)
        {
            ResponseOffSetPaginator<User> studentsPaged = await _userRepository.GetStudentsByLicenseCategoryPaged(offset, limit, driverLicenseCategory);

            return new ResponseOffSetPaginatorDto<UserResponseDTO>
            {
                Data = _mapping.Map<List<UserResponseDTO>>(studentsPaged.Data),
                TotalItems = studentsPaged.TotalItemsCount,
                PageNumber = (offset / limit) + 1,
                PageSize = limit,
                TotalPages = (int)Math.Ceiling((double)studentsPaged.TotalItemsCount / limit)

            };
        }


        public async Task<List<UserResponseDTO>> SearchStudentsByEmailCpfName(string searchTerm, string driverLicenseCategory)
        {
            List<User> students = await _userRepository.GetStudentsByEmailCpfNameWithCategory(searchTerm, driverLicenseCategory);

            List<UserResponseDTO> userResponseDTOs = this.ConvertListUsersToResponse(students);

            return userResponseDTOs;

        }

        public async Task<List<UserResponseDTO>> SearchTeachersByEmailCpfName(string searchTerm, string driverLicenseCategory)
        {
            List<User> teachers = await _userRepository.GetTeachersByEmailCpfNameWithCategory(searchTerm, driverLicenseCategory);

            List<UserResponseDTO> userResponseDTOs = this.ConvertListUsersToResponse(teachers);

            return userResponseDTOs;
        }

        private List<UserResponseDTO> ConvertListUsersToResponse(List<User> users)
        {
            List<UserResponseDTO> userResponseDTOs = new List<UserResponseDTO>();

            foreach (User user in users)
            {

                userResponseDTOs.Add(new UserResponseDTO
                {
                    Cpf = user.Cpf,
                    Email = user.Email,
                    Name = user.Name,
                    Phone = user.Phone,
                    Role = user.Role,

                });

            }

            return userResponseDTOs;
        }

        public async Task<List<UserResponseDTO>> SearchTeachersAndStudentsByEmailCpfName(string searchTerm)
        {
            List<User> teachers = await _userRepository.GetStudentsTeachersByEmailCpfName(searchTerm);

            List<UserResponseDTO> userResponseDTOs = this.ConvertListUsersToResponse(teachers);

            return userResponseDTOs;
        }

        public async Task<ResponseOffSetPaginatorDto<UserResponseDTO>> GetTeachersAndStudentsPaged(int offset, int limit)
        {
            ResponseOffSetPaginator<User> entitysPaged = await _userRepository.GetStudentsTeachersPaged(offset, limit);

            return new ResponseOffSetPaginatorDto<UserResponseDTO>
            {
                Data = _mapping.Map<List<UserResponseDTO>>(entitysPaged.Data),
                TotalItems = entitysPaged.TotalItemsCount,
                PageNumber = (offset / limit) + 1,
                PageSize = limit,
                TotalPages = (int)Math.Ceiling((double)entitysPaged.TotalItemsCount / limit)

            };
        }
    }
}
