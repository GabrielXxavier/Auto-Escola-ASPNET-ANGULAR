using AutoEscola.Application.Dtos;
using AutoEscola.Application.Dtos.Assas.AssasCustumer;
using AutoEscola.Application.Dtos.Customer;
using AutoEscola.Application.Interfaces;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Repository.Interfaces;
using AutoMapper;

namespace AutoEscola.Application.Services
{
    public class CustomerServices : ICustomer
    {

        private readonly IAssas _assas;
        private readonly IMapper _mapping;
        private readonly ICustomerRepository _repository;
        private readonly IUser _user;
        public CustomerServices(ICustomerRepository repository, IMapper mappingProfile, IAssas assas, IUser user)
        {
            _assas = assas;
            _repository = repository;
            _mapping = mappingProfile;
            _user = user;

        }
        public async Task<ResponseModel<CreatedCustomerDto>> Add(CreateCustomerDto createCustomerDto)
        {

            var user = await _user.GetForId(createCustomerDto.UserId);

            CreateAssasCustomerDto createAssasCustomerDto = new CreateAssasCustomerDto
            {
                Name = user.Data.Name,
                CpfCnpj = user.Data.Cpf,
                Email = user.Data.Email
            };


            ResponseAssasCustomerDto createdAssasCustomer;
            try
            {
                createdAssasCustomer = await _assas.CreateCustomer(createAssasCustomerDto);

            } catch (Exception ex)
            {
                return new ResponseModel<CreatedCustomerDto>
                {
                    Message = ex.Message,
                    Status = false
                };
            }

            var customer = new Customer
            {
                Id = createdAssasCustomer.Id,
                UserId = createCustomerDto.UserId,
            };

            var customerCreated = await _repository.Add(customer);

            var customerResponse = _mapping.Map<CreatedCustomerDto>(customerCreated);
            return new ResponseModel<CreatedCustomerDto>
            {
                Data = customerResponse,
                Message = "user created sucess!!",
                Status = true
            };
        }

        public async Task<ResponseModel<ResponseCustomerDto>> GetForId(string id)
        {
            Customer customer = await _repository.GetForId(id);

            var customerResponse = _mapping.Map<ResponseCustomerDto>(customer);
            return new ResponseModel<ResponseCustomerDto>
            {
                Data = customerResponse,
                Message = "get Customer",
                Status = true
            };
        }

        public async Task<ResponseModel<ResponseCustomerDto>> GetForUserId(Guid id)
        {
            Customer customer = await _repository.GetForUserId(id);

            var customerResponse = _mapping.Map<ResponseCustomerDto>(customer);
            return new ResponseModel<ResponseCustomerDto>
            {
                Data = customerResponse,
                Message = "get Customer",
                Status = true
            };
        }
    }
}
