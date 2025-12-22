using System.ComponentModel.DataAnnotations;

namespace AutoEscola.Application.Dtos.Class
{
    public class ResponseClassEntitysDto
    {
        public Guid Id { get; set; }

        public string Cpf { get; set; }

        public string Name { get; set; }

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        public string Role { get; set; }

        [DataType(DataType.PhoneNumber)]

        public string Phone { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
