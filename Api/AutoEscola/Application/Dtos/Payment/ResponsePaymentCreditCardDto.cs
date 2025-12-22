namespace AutoEscola.Application.Dtos.Payment;

public class ResponsePaymentCreditCardDto
{
    public Guid Id { get; set; }

    public string Status { get; set; }

    public DateTime? PaymentDate { get; set; }


}
