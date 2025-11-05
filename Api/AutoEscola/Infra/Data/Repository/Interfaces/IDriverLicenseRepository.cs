using AutoEscola.Domain.Models;
using AutoEscola.Domain.Models.Enums;

namespace AutoEscola.Infra.Data.Repository.Interfaces
{
    public interface IDriverLicenseRepository
    {
        Task<List<DriverLicense>> GetAll();
        Task<DriverLicense> GetForId(string id);
        Task<DriverLicense> Add(DriverLicense driverLicense);
        Task<DriverLicense> Update(DriverLicense driverLicense);
        Task<DriverLicense> Delete(string id);
    }
}
