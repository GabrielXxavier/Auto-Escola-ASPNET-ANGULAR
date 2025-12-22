using AutoEscola.Domain.Models;

namespace AutoEscola.Infra.Data.Repository.Interfaces
{
    public interface ICustomerRepository
    {

        Task<Customer> GetForUserId(Guid id);

        Task<Customer> GetAll();

        Task<Customer> Add(Customer customer);

        Task<Customer> GetForId(string id);

    }
}
