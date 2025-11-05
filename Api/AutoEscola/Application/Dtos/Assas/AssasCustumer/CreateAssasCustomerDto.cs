namespace AutoEscola.Application.Dtos.Assas.AssasCustumer
{
    public record CreateAssasCustomerDto
    {
        public string Name { get; set; }
        
        public string CpfCnpj { get; set; }

        public string Email { get; set; }

    }
}
