using AutoEscola.Application.Dtos;
using AutoEscola.Application.Dtos.Student;
using AutoEscola.Application.Interfaces;
using AutoEscola.Application.Services.Dtos;
using AutoEscola.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoEscola.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        readonly IUser _service;
        public UserController(IUser service) 
        {
            _service = service;
        }
        

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody]UserCreateDTO user)
        {
            return Ok(await _service.CreateUser(user));
           
        }
       
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> Get(Guid id)
        {
            return Ok(await _service.GetForId(id));
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllUsers());
        }
        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] Guid id)
        {
            return Ok(await _service.DeleteUser(id));
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UserUpdateDTO user)
        {
            return Ok(await _service.UpdateUser(user));
        }
    }
}
