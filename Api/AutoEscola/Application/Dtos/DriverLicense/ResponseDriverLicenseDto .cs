using AutoEscola.Domain.Models;
using AutoEscola.Domain.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace AutoEscola.Application.Services.Dtos
{
    public class ResponseDriverLicenseDto
    {
        public string Category { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        public int TotalClassroomLesson { get; set; }

        public int TotalDrivingLesson { get; set; }
    }
}
