namespace AutoEscola.Domain.Models
{
    public class CreditCard
    {
        public string HolderName { get; set; }

        public string Number { get; set; }

        public int ExpiryMonth { get; set; }

        public int ExpiryYear { get; set; }

        public int Ccv { get; set; }

    }
}
