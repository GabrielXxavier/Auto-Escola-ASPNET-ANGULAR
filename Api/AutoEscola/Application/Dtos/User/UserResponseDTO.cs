using AutoEscola.Domain.Models;
using AutoEscola.Domain.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace AutoEscola.Application.Dtos
{
    public class UserResponseDTO
    {
        public Guid Id { get; private set; }
        public string Cpf { get; set; }
        public string Name { get; set; }

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        public string Role { get; set; }

        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; }

    }
}
