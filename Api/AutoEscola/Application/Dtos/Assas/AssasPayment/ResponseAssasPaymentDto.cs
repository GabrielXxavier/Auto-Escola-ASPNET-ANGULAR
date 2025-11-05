namespace AutoEscola.Application.Dtos.Assas.AssasPayment
{
    public class ResponseAssasPaymentDto
    {
        public string Id { get; set; }

        public string Customer { get; set; }

        public decimal Value { get; set; }

        public string BillingType { get; set; }

        public string Status { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string? EncodedImage { get; set; }

        public string? Payload { get; set; }

    }
}
