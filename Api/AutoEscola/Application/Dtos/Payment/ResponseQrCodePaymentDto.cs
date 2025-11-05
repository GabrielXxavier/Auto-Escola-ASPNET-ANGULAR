namespace AutoEscola.Application.Dtos.Payment
{
    public class ResponseQrCodePaymentDto
    {
        public string EncodedImage { get; set; }

        public string Payload { get; set; }

        public string ExpirationDate { get; set; }

    }
}
