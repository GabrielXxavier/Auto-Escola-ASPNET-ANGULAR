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
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDTO user)
        {
            return Ok(await _service.CreateUser(user));

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            return Ok(await _service.GetForId(id));
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllUsers());
        }

        [HttpGet("Student")]
        public async Task<IActionResult> GetAllStudents()
        {
            return Ok(await _service.GetAllStudents());
        }

        [HttpGet("Student/Paged")]
        public async Task<IActionResult> GetStudentsByLicenseCategoryPaged([FromQuery] int offSet, [FromQuery] int limit, [FromQuery] string? driverLicenseCategory)
        {
            return Ok(await _service.GetStudentsPaged(offSet, limit, driverLicenseCategory));
        }


        [HttpGet("Teacher")]
        public async Task<IActionResult> GetAllTeachers()
        {
            return Ok(await _service.GetAllTeachers());
        }

        [HttpGet("Teacher/Paged")]
        public async Task<IActionResult> GetTeachersPaged([FromQuery] int offSet, [FromQuery] int limit, [FromQuery] string? driverLicenseCategory)
        {
            return Ok(await _service.GetTeachersPaged(offSet, limit, driverLicenseCategory));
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

        [HttpGet("Student/Search")]
        public async Task<IActionResult> SearchStudentsByEmailCpfName([FromQuery] string searchTerm, [FromQuery] string? driverLicenseCategory)
        {
            return Ok(await _service.SearchStudentsByEmailCpfName(searchTerm, driverLicenseCategory));
        }

        [HttpGet("Teacher/Search")]
        public async Task<IActionResult> SearchTeachersByEmailCpfName([FromQuery] string searchTerm, [FromQuery] string driverLicenseCategory)
        {
            return Ok(await _service.SearchTeachersByEmailCpfName(searchTerm, driverLicenseCategory));
        }

        [HttpGet("TeacherStudent/Search")]
        public async Task<IActionResult> SearchStudentAndTeachers([FromQuery] string searchTerm)
        {
            return Ok(await _service.SearchTeachersAndStudentsByEmailCpfName(searchTerm));
        }

        [HttpGet("TeacherStudent/Paged")]
        public async Task<IActionResult> GetStudentsAndTeachersPaged([FromQuery] int offSet, [FromQuery] int limit)
        {
            return Ok(await _service.GetTeachersAndStudentsPaged(offSet, limit));
        }

    }
}
