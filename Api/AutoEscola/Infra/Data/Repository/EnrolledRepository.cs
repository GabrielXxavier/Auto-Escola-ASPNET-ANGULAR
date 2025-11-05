using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Context;
using AutoEscola.Infra.Data.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoEscola.Infra.Data.Repository
{
    public class EnrolledRepository: IEnrolledRepository
    {

        private readonly AutoEscolaContext _context;

        public EnrolledRepository(AutoEscolaContext context)
        {
            _context = context;
        }
        public async Task<Enrolled> Add(Enrolled order)
        {
            _context.Enrolleds.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }
        public async Task<List<Enrolled>> GetAll()
        {
            return await _context.Enrolleds.ToListAsync();
        }

        public async Task<Enrolled> GetForId(Guid id)
        {
            return await _context.Enrolleds.Where(o => o.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Enrolled> Update(Enrolled enrolled)
        {
            var response = await GetForId(enrolled.Id);

            response.UserId = enrolled.UserId != Guid.Empty ? enrolled.UserId : response.UserId;
            response.InitialDate = enrolled.InitialDate != default ? enrolled.InitialDate : response.InitialDate;
            response.CompletionDate = enrolled.CompletionDate ?? response.CompletionDate;
            response.DriverLincenseID = enrolled.DriverLincenseID ?? response.DriverLincenseID;

            _context.Enrolleds.Entry(response).State = EntityState.Modified;

            await _context.SaveChangesAsync();
            return response;
        }

        public async Task<Enrolled> GetForUesrId(Guid id)
        {
            return await _context.Enrolleds.Where(o => o.UserId == id).FirstOrDefaultAsync();   
        }
    }
}
