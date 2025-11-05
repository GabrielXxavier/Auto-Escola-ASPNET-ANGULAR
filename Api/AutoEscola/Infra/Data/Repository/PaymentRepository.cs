using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Context;
using AutoEscola.Infra.Data.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoEscola.Infra.Data.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AutoEscolaContext _context;

        public PaymentRepository(AutoEscolaContext context)
        {
            _context = context;
        }
        public async Task<Payment> Add(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<List<Payment>> GetAll()
        {
            return await _context.Payments.ToListAsync();
        }

        public async Task<Payment> GetForId(Guid Id)
        {
            Payment payment = await _context.Payments.Where(p => p.Id == Id).FirstOrDefaultAsync();

            return payment;
        }

        public async Task<Payment> GetForUserId(Guid userId)
        {
            Payment payment = await _context.Payments.Where(p => p.UserId == userId).FirstOrDefaultAsync();

            return payment;
        }

        public Task<Payment> Update(Payment payment)
        {
            throw new NotImplementedException();
        }
    }
}
