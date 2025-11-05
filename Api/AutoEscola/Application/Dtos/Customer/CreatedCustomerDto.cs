using AutoEscola.Domain.Models;

namespace AutoEscola.Application.Dtos.Customer
{
    public class CreatedCustomerDto
    {
       
        public string Id { get; set; } = null!;

        public Guid UserId { get; set; }

    }
}
