using AutoEscola.Domain.Models;

namespace AutoEscola.Infra.Data.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAll();
        Task<User> GetForId(Guid id);
        Task<User> GetForEmail(string email);

        Task<User> GetForCpf(string cpf);
        Task<User> Add(User user);
        Task<User> Update(User user);
        Task<User> Delete(Guid id);
    }
}

