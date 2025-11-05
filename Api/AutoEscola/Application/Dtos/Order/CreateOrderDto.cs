namespace AutoEscola.Application.Dtos.Order
{
    public class CreateOrderDto
    {
        public string ItemId { get; set; }

        public Guid UserId { get; set; }

    }
}
