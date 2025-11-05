using AutoEscola.Application.Dtos;
using AutoEscola.Application.Dtos.Assas;
using AutoEscola.Application.Dtos.Customer;
using AutoEscola.Application.Dtos.DriverLicense;
using AutoEscola.Application.Interfaces;
using AutoEscola.Application.Services.Externals;
using AutoEscola.Domain.Models;
using Microsoft.AspNetCore.DataProtection.KeyManagement.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace AutoEscola.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : Controller
    {

        private readonly ICustomer _service;

        private readonly IConfiguration _configuration;
        public CustomerController(ICustomer service, IConfiguration configuration)
        {
            _service = service;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> AddCustomer([FromBody] CreateCustomerDto createCustomerDto)
        {
            var response = await _service.Add(createCustomerDto);
            return Ok(response);
        }

        [HttpGet("userId/{userId}")]
        public async Task<IActionResult> GetCustumerForUserId(Guid userId)
        {
            var response = await _service.GetForUserId(userId);
            return Ok(response);
        }

        [HttpGet("id/{id}")]
        public async Task<IActionResult> GetCustumerForId(string id)
        {
            var response = await _service.GetForId(id);
            return Ok(response);
        }
    }
}
