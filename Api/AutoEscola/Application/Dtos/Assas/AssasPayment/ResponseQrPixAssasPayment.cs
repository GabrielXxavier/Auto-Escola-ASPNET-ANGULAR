namespace AutoEscola.Application.Dtos.Assas.AssasPayment
{
    public class ResponseQrPixAssasPayment
    {
        public string EncodedImage { get; set; }

        public string Payload { get; set; }

        public string ExpirationDate { get; set; }

    }
}
