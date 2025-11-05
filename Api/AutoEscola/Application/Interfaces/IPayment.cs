using AutoEscola.Application.Dtos.Payment;

namespace AutoEscola.Application.Interfaces
{
    public interface IPayment
    {
    
        Task<ResponsePaymentCreditCardDto> PayPaymentCreditCard(CreatePaymentDto dto);

        Task<ResponseQrCodePaymentDto> GetQrCodePayment(CreatePaymentDto dto);

    }
}
