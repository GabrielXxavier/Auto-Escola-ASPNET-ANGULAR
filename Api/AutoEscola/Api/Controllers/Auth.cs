using AutoEscola.Application.Dtos;
using AutoEscola.Application.Dtos.DriverLicense;
using AutoEscola.Application.Interfaces;
using Microsoft.AspNetCore.DataProtection.KeyManagement.Internal;
using Microsoft.AspNetCore.Mvc;

namespace AutoEscola.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {

        private readonly IAuthUser _service;

        private readonly IConfiguration _configuration;
        public AuthController(IAuthUser service, IConfiguration configuration)
        {
            _service = service;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] AuthUserLoginDto authUserLogin)
        {
            var token = await _service.Login(authUserLogin);

            if (token.Data == null)
            {
                return Unauthorized();

            }

            return Ok(token);
        }

        [HttpGet]
        public string Get()
        {
             var texto = _configuration["Teste:texto"];
            return texto;
        }
    }
}
