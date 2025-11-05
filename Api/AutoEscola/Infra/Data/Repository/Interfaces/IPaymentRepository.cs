using AutoEscola.Domain.Models;

namespace AutoEscola.Infra.Data.Repository.Interfaces
{
    public interface IPaymentRepository
    {

        Task<Payment> Add(Payment payment);
        Task<Payment> Update(Payment payment);
        Task<List<Payment>> GetAll();
        Task<Payment> GetForId(Guid orderId);
        Task<Payment> GetForUserId(Guid userId);

    }
}
