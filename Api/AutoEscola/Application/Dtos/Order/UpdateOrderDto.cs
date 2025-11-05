using System.Runtime.CompilerServices;

namespace AutoEscola.Application.Dtos.Order
{
    public class UpdateOrderDto
    {
        public string Id { get; set; }
        public string? AssasId { get; set; }

        public string? Status { get; set; }

        public string? ItemId { get; set; }

        public Guid? UserId { get; set; }
    }
}
