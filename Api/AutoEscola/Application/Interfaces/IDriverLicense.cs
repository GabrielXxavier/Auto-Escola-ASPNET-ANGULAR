using AutoEscola.Application.Dtos.DriverLicense;
using AutoEscola.Application.Services.Dtos;
using AutoEscola.Domain.Models;
using AutoEscola.Domain.Models.Enums;

namespace AutoEscola.Application.Interfaces
{
    public interface IDriverLincense
    {
       
        Task<ResponseModel<List<ResponseDriverLicenseDto>>> GetAll();
        Task<ResponseModel<ResponseDriverLicenseDto>> GetForId(string id);
        Task<ResponseModel<ResponseDriverLicenseDto>> Add(CreateDriverLicenseDTO driverLicense);
        Task<ResponseModel<ResponseDriverLicenseDto>> Update(UpdateDriverLicenseDto driverLicense);
        Task<ResponseModel<ResponseDriverLicenseDto>> Delete(string id);
    }
}
