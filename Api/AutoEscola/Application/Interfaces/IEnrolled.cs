using AutoEscola.Application.Dtos.Enrolled;

namespace AutoEscola.Application.Interfaces
{
    public interface IEnrolled
    {

        public Task<ResponseEnrolledDto> CreateEnrolled(CreateEnrolledDto createEnrolledDto);

        public Task<ResponseEnrolledDto> FinalizeEnrolled(Guid id);
    }
}
