using AutoEscola.Application.Dtos.DriverLicense;
using AutoEscola.Application.Interfaces;
using Microsoft.AspNetCore.DataProtection.KeyManagement.Internal;
using Microsoft.AspNetCore.Mvc;

namespace AutoEscola.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class DriverLicenseController : Controller
    {

        private readonly IDriverLincense _service;
        public DriverLicenseController(IDriverLincense service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateDriverLicenseDTO driverLicense)
        {
            return Ok(await _service.Add(driverLicense));
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAll());
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody]UpdateDriverLicenseDto driverLicense)
        {
            return Ok(_service.Update(driverLicense));
        }
    }
}
