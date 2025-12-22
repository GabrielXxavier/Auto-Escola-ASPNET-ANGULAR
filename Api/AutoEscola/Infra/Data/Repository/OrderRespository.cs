using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Context;
using AutoEscola.Infra.Data.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoEscola.Infra.Data.Repository
{
    public class OrderRespository : IOrderRepository
    {

        private readonly AutoEscolaContext _context;

        public OrderRespository(AutoEscolaContext context)
        {
            _context = context;
        }
        public async Task<Order> Add(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }
        public async Task<List<Order>> GetAll()
        {
            return await _context.Orders.Where(o => o.Status != "expired").ToListAsync();
        }

        public async Task<Order> GetForId(Guid id)
        {
            return await _context.Orders.Where(o => o.Id == id && o.Status != "expired").FirstOrDefaultAsync();
        }

        public async Task<Order> Update(Order order)
        {
            var response = await GetForId(order.Id);

            response.DateCreated = order.DateCreated ?? response.DateCreated;
            response.ItemId = order.ItemId ?? response.ItemId;
            response.Status = order.Status ?? response.Status;

            response.UserId = order.UserId != Guid.Empty ? order.UserId : response.UserId;

            _context.Orders.Entry(response).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return response;
        }
        public async Task<Order> Delete(Guid id)
        {
            var order = await GetForId(id);
            order.Status = "expired";
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order> GetForUserIdAndCategory(Guid id, string category)
        {
            return await _context.Orders.Where(o => o.UserId == id && o.ItemId == category && o.Status == "PENDING").FirstOrDefaultAsync();
        }
    }
}
