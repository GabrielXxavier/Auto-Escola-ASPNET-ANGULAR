using AutoEscola.Infra.Data.Context;
using AutoEscola.Domain.Models;
using Microsoft.EntityFrameworkCore;
using AutoEscola.Infra.Data.Repository.Interfaces;

namespace AutoEscola.Infra.Data.Repository 
{
    public class UserRepository : IUserRepository
    {
        private readonly AutoEscolaContext _context;

        public UserRepository(AutoEscolaContext context)
        {
            _context = context;
        }
        public async Task<User> Add(User user)
        {
            _context.User.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> Delete(Guid id)
        {
            var user = await GetForId(id);
            user.IsDeleted = true;
            await _context.SaveChangesAsync(); 
            return user;
        }

        public async Task<List<User>> GetAll()
        {
            return await _context.User.Where(u=> u.IsDeleted == false ).ToListAsync();
        }

        public async Task<User> GetForId(Guid id)
        {
            return await _context.User.Where(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task<User> GetForEmail(string email)
        {
            return await _context.User.Where(u => u.Email == email).FirstOrDefaultAsync();
        }
        public async Task<User> GetForCpf(string cpf)
        {
            return await _context.User.Where(u => u.Cpf == cpf).FirstOrDefaultAsync();
        }
        public async Task<User> Update(User user)
        {

            var response = await GetForId(user.Id);

            response.Name = user.Name ?? response.Name ;
            response.Email = user.Email ?? response.Email ;
            response.Phone = user.Phone ?? response.Phone ;
            response.Password = user.Password ?? response.Password ;


            _context.User.Entry(response).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return response;

        }
    }
}
