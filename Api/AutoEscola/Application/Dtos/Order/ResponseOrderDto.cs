using AutoEscola.Application.Services.Dtos;
using AutoEscola.Domain.Models;

namespace AutoEscola.Application.Dtos.Order
{
    public class ResponseOrderDto
    {
        public Guid Id { get; set; }

        public string? AssasId { get; set; }

        public DateOnly DateCreated { get; set; }

        public string Status { get; set; }

        public ResponseDriverLicenseDto DriverLicense { get; set; }

        public Guid UserId { get; set; }
    }
}
