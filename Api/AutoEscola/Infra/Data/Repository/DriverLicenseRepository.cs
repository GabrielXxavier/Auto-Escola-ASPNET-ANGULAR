using AutoEscola.Application.Interfaces;
using AutoEscola.Domain.Models;
using AutoEscola.Domain.Models.Enums;
using AutoEscola.Infra.Data.Context;
using AutoEscola.Infra.Data.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoEscola.Infra.Data.Repository
{
    public class DriverLicenseRepository : IDriverLicenseRepository
    {
        private readonly AutoEscolaContext _context;

        public DriverLicenseRepository(AutoEscolaContext context)
        {
            _context = context;
        }

        public async Task<DriverLicense> Add(DriverLicense driverLicense)
        {
            _context.DriverLicenses.Add(driverLicense);
            await _context.SaveChangesAsync();
            return driverLicense;
        }

        public async Task<DriverLicense> Delete(string id)
        {
            var driverLicense = await GetForId(id);
            driverLicense.IsDeleted = true;
            await _context.SaveChangesAsync();
            return driverLicense;
        }

        public async Task<List<DriverLicense>> GetAll()
        {
            return await _context.DriverLicenses.ToListAsync();
        }

        public async Task<DriverLicense> GetForId(string id)
        {
            return await _context.DriverLicenses.Where(d => d.Category == id).FirstOrDefaultAsync();
        }

        public async Task<DriverLicense> Update(DriverLicense driverLicense)
        {
            var response = await GetForId(driverLicense.Category);

            _context.DriverLicenses.Entry(response).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return response;
        }
    }
}
