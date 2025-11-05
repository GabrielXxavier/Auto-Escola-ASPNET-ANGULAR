using AutoEscola.Application.Dtos.Assas.AssasCustumer;
using AutoEscola.Application.Dtos.Assas.AssasPayment;
using Microsoft.OpenApi.Any;

namespace AutoEscola.Application.Interfaces
{
    public interface IAssas
    {
        public Task<ResponseAssasCustomerDto> CreateCustomer(CreateAssasCustomerDto createAssasCustomerDto);

        public Task<ResponseAssasPaymentDto> PayPayment(PayAssasPaymentDto payAssasPaymentDto);

        public Task<ResponseAssasPaymentDto> CreatePayment(PayAssasPaymentDto payAssasPaymentDto);

        public Task<ResponseQrPixAssasPayment> CreateQrCodePix(string paymentId);

    }
}
