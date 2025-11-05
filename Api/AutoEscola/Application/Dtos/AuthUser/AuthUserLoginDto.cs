using AutoEscola.Domain.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace AutoEscola.Application.Dtos
{
    public class AuthUserLoginDto
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
       
    }
}
