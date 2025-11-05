using AutoEscola.Application.Dtos.Enrolled;
using AutoEscola.Application.Interfaces;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Repository.Interfaces;
using AutoMapper;

namespace AutoEscola.Application.Services
{
    public class EnrolledServices : IEnrolled
    {
        private readonly IEnrolledRepository _enrolledRepository;
        private readonly IMapper _mapping;
        public EnrolledServices(IEnrolledRepository enrolledRepository, IMapper mapping)
        {
            _enrolledRepository = enrolledRepository;
            _mapping = mapping;
        }
        public async Task<ResponseEnrolledDto> CreateEnrolled(CreateEnrolledDto createEnrolledDto)
        {

            Enrolled enrolled = new Enrolled
            {
                DriverLincenseID = createEnrolledDto.DriverLincenseID,
                Id = Guid.NewGuid(),
                UserId = createEnrolledDto.UserId,
                InitialDate = DateOnly.FromDateTime(DateTime.UtcNow)

            };

            enrolled = await _enrolledRepository.Add(enrolled);

            ResponseEnrolledDto enrolledReponse = _mapping.Map<ResponseEnrolledDto>(enrolled);

            return enrolledReponse;
        }

        public async Task<ResponseEnrolledDto> FinalizeEnrolled(Guid id)
        {
            Enrolled enrolled = new Enrolled
            {
                CompletionDate = DateOnly.FromDateTime(DateTime.UtcNow),
                
            };

            enrolled = await _enrolledRepository.Update(enrolled);

            ResponseEnrolledDto enrolledReponse = _mapping.Map<ResponseEnrolledDto>(enrolled);

            return enrolledReponse;
        }
    }
}
