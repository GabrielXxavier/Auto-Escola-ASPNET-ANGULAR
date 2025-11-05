using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Context;
using AutoEscola.Infra.Data.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoEscola.Infra.Data.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AutoEscolaContext _context;

        public CustomerRepository(AutoEscolaContext context)
        {
            _context = context;
        }

        public async Task<Customer> Add(Customer customer)
        {
            _context.Customer.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<Customer> GetAll()
        {
            return await _context.Customer.FindAsync();
        }

        public async Task<Customer> GetForId(string id)
        {
            return await _context.Customer.Where(d => d.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Customer> GetForUserId(Guid id)
        {
            return await _context.Customer.Where(d => d.UserId == id).FirstOrDefaultAsync();
        }

    }
}
