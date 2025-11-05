using AutoEscola.Domain.Models;
using AutoEscola.Domain.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace AutoEscola.Application.Dtos
{
    public class UserCreateDTO
    {
        public Guid Id { get; private set; }
        public string Name { get; set; }

        public string Email { get; set; }

        public string Cpf { get; set; }

        public string Phone { get; set; }

        public string Password { get; set; }

    }
}
