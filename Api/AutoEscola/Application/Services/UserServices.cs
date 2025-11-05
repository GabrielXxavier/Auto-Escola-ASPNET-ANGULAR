using AutoEscola.Application.Dtos;
using AutoEscola.Application.Dtos.Student;
using AutoEscola.Application.Interfaces;
using AutoEscola.Application.Services.Mapping;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Repository.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AutoEscola.Application.Services
{
    public class UserServices : IUser
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapping;

        public UserServices(IUserRepository repository, IMapper mappingProfile) 
        {
            _repository = repository;
            _mapping = mappingProfile;
        }
        public async Task<ResponseModel<UserResponseDTO>> CreateUser(UserCreateDTO userCreateDTO)
        {

            var user = _mapping.Map<User>(userCreateDTO);

            var userRecuperated = await _repository.GetForEmail(userCreateDTO.Email);
            if (userRecuperated !=  null)
            {
                return new ResponseModel<UserResponseDTO>
                {
                    Message = "Email in use",
                    Status = false
                };
            }

            userRecuperated = await _repository.GetForCpf(userCreateDTO.Cpf);
            await _repository.Add(user);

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
            var user = await _repository.Delete(id);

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
            var users = await _repository.GetAll();
         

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
            var user = await _repository.GetForId(id);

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
            var user = _mapping.Map<User>(userUpdateDTO);

            user = await _repository.Update(user);

            var userReponse = _mapping.Map<UserResponseDTO>(user);

            return new ResponseModel<UserResponseDTO>
            {
                Data = userReponse,
                Message = "user updated",
                Status = true
            };

        }

    }
}
