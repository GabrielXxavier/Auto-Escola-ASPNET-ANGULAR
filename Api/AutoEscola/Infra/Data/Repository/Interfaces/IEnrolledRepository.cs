using AutoEscola.Domain.Models;

namespace AutoEscola.Infra.Data.Repository.Interfaces
{
    public interface IEnrolledRepository
    {
        Task<Enrolled> Add(Enrolled enrolled);

        Task<Enrolled> GetForId(Guid id);

        Task<List<Enrolled>> GetAll();

        Task<Enrolled> Update(Enrolled enrolled);

        Task<Enrolled> GetForUesrId(Guid id);


    }
}
