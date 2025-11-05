using AutoEscola.Domain.Models.Enums;

namespace AutoEscola.Application.Dtos.DriverLicense
{
    public class UpdateDriverLicenseDto
    {
        public string Category { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        public int TotalClassroomLesson { get; set; }

        public int TotalDrivingLesson { get; set; }
    }
}
