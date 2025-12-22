using AutoEscola.Application.Dtos.Class;
using AutoEscola.Application.Dtos.DriverLicense;
using AutoEscola.Application.Interfaces;
using AutoEscola.Infra.Data.Repository.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AutoEscola.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClass _service;

        public ClassController(IClass service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateClass([FromBody] CreateClassDto createClassDto)
        {
            return Ok(await _service.AddClass(createClassDto));

        }

        [HttpDelete]
        public async Task<IActionResult> DeleteClass([FromQuery] Guid id)
        {
            await _service.DeleteClass(id);
            return Ok();

        }

        [HttpGet]
        public async Task<IActionResult> GetAllClasses()
        {
            return Ok(await _service.GetAllClasses());
        }

        [HttpPost("Student")]
        public async Task<IActionResult> AddStudentToClass([FromBody] CreateClassStudentDto createClassStudentDto)
        {
           
            return Ok(await _service.AddStudentToClass(createClassStudentDto));

        }

        [HttpGet("Student/{id}")]
        public async Task<IActionResult> GetAllStudentsInClass(Guid id)
        {

            return Ok(await _service.GetAllStudentsInClass(id));

        }

        [HttpDelete("Student")]
        public async Task<IActionResult> RemoveStudentToClass([FromBody] DeleteClassEntityDto deleteClassStudentDto)
        {

            return Ok(await _service.RemoveStudentToClass(deleteClassStudentDto));

        }

        [HttpPost("Teacher")]
        public async Task<IActionResult> AddTeacherToClass([FromBody] CreateClassTeacherDto createClassTeacherDto)
        {
            return Ok(await _service.AddTeacherToClass(createClassTeacherDto));
             
        }

        [HttpGet("Teacher/{id}")]
        public async Task<IActionResult> GetAllTeacherInClass(Guid id)
        {
            return Ok(await _service.GetAllTeachersInClass(id));
        }

        [HttpDelete("Teacher")]
        public async Task<IActionResult> RemoveTeacherToClass([FromBody] DeleteClassEntityDto deleteClassTeacherDto)
        {

            return Ok(await _service.RemoveTeacherToClass(deleteClassTeacherDto));

        }

    }
}
