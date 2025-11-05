using AutoEscola.Application.Dtos;
using AutoEscola.Application.Dtos.Order;
using AutoEscola.Application.Dtos.Student;
using AutoEscola.Domain.Models;

namespace AutoEscola.Application.Interfaces
{
    public interface IOrder
    {
        Task<ResponseOrderDto> FindOrCreate(CreateOrderDto orderCreateDTO);
        Task<List<ResponseOrderDto>> GetAll();
        Task<ResponseOrderDto> GetForId(Guid Id);
        Task<ResponseOrderDto> Create(CreateOrderDto orderCreateDTO);
        Task<ResponseOrderDto> Update(UpdateOrderDto orderCreateDTO);
        Task<ResponseOrderDto> Delete(Guid id);
        Task<ResponseOrderDto> GetForUserIdAndCategory(Guid Id, string category);

    }
}
