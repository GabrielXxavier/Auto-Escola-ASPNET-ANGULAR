using AutoEscola.Domain.Models;

namespace AutoEscola.Infra.Data.Repository.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAll();
        Task<Order> GetForId(Guid id);
        Task<Order> Add(Order order);
        Task<Order> Update(Order order);
        Task<Order> Delete(Guid id);
        Task<Order> GetForUserIdAndCategory(Guid id, string category);
    }
}
