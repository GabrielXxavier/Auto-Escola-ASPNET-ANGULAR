using AutoEscola.Application.Dtos.DriverLicense;
using AutoEscola.Application.Interfaces;
using AutoEscola.Application.Services.Dtos;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Repository.Interfaces;
using AutoMapper;

namespace AutoEscola.Application.Services
{
    public class DriverLicenseServices : IDriverLincense
    {
        private readonly IDriverLicenseRepository _repository;
        private readonly IMapper _mapping;

        public DriverLicenseServices(IDriverLicenseRepository repository, IMapper mappingProfile)
        {
            _repository = repository;
            _mapping = mappingProfile;
        }
        public async Task<ResponseModel<ResponseDriverLicenseDto>> Add(CreateDriverLicenseDTO driverLicenseCreateDTO)
        {
            var driverLicense = _mapping.Map<DriverLicense>(driverLicenseCreateDTO);
            await _repository.Add(driverLicense);
            var driverLicenseResponse = _mapping.Map<ResponseDriverLicenseDto>(driverLicense);

            return new ResponseModel<ResponseDriverLicenseDto>
            {
                Data = driverLicenseResponse,
                Message = "Student created sucess!!",
                Status = true
            };

        }

        public async Task<ResponseModel<ResponseDriverLicenseDto>> Delete(string id)
        {
            var driverLicense = await _repository.Delete(id);

            var driverLicenseResponse = _mapping.Map<ResponseDriverLicenseDto>(driverLicense);
            return new ResponseModel<ResponseDriverLicenseDto>
            {
                Data = driverLicenseResponse,
                Message = "Student deleted with sucess!!",
                Status = true
            };
        }

        public async Task<ResponseModel<List<ResponseDriverLicenseDto>>> GetAll()
        {
            var driverLicenses = await _repository.GetAll();

            var driverLicenseResponse = _mapping.Map<List<ResponseDriverLicenseDto>>(driverLicenses);

            return new ResponseModel<List<ResponseDriverLicenseDto>>
            {
                Data = driverLicenseResponse,
                Message = "All Driver Licenses",
                Status = true
            };
        }

        public async Task<ResponseModel<ResponseDriverLicenseDto>> GetForId(string id)
        {
            var driverLicense = await _repository.GetForId(id);

            var driverLicenseResponse = _mapping.Map<ResponseDriverLicenseDto>(driverLicense);

            return new ResponseModel<ResponseDriverLicenseDto>
            {
                Data = driverLicenseResponse,
                Message = "Get driver License",
                Status = true
            };
        }

        public async Task<ResponseModel<ResponseDriverLicenseDto>> Update(UpdateDriverLicenseDto driverLicenseUpdateDTO)
        {
            var driverLicense = _mapping.Map<DriverLicense>(driverLicenseUpdateDTO);

            driverLicense = await _repository.Update(driverLicense);

            var driverLicenseReponse = _mapping.Map<ResponseDriverLicenseDto>(driverLicense);

            return new ResponseModel<ResponseDriverLicenseDto>
            {
                Data = driverLicenseReponse,
                Message = "Driver Licese updated",
                Status = true
            };
        }
    }
}
