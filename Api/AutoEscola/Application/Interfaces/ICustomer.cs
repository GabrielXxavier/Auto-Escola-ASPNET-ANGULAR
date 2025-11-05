using AutoEscola.Application.Dtos.Assas;
using AutoEscola.Application.Dtos.Customer;
using AutoEscola.Domain.Models;

namespace AutoEscola.Application.Interfaces
{
    public interface ICustomer
    {
        public Task<ResponseModel<CreatedCustomerDto>> Add(CreateCustomerDto createCustomerDto);

        public Task<ResponseModel<ResponseCustomerDto>> GetForId(string id);

        public Task<ResponseModel<ResponseCustomerDto>> GetForUserId(Guid id);
    }
}
