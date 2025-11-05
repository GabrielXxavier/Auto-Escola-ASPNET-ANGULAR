namespace AutoEscola.Application.Dtos.Assas.AssasCustumer
{
    public record ResponseAssasCustomerDto
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public DateTime DateCreated { get; set; }
    }
}
