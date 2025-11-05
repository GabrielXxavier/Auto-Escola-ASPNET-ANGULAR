using AutoEscola.Application.Dtos.Assas.AssasPayment;
using AutoEscola.Application.Dtos.Enrolled;
using AutoEscola.Application.Dtos.Payment;
using AutoEscola.Application.Interfaces;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Repository;
using AutoEscola.Infra.Data.Repository.Interfaces;
using AutoEscola.Models;
using AutoMapper;
using Microsoft.Identity.Client;

namespace AutoEscola.Application.Services
{
    public class PaymentServices : IPayment
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IAssas _assas;
        private readonly IMapper _mapping;
        private readonly IEnrolled _enrolled;
        public PaymentServices(IPaymentRepository paymentRepository, IMapper mapping, IAssas assas, ICustomerRepository customerRepository, IEnrolled enrolled, IOrderRepository orderRepository)
        {
            _mapping = mapping;
            _paymentRepository = paymentRepository;
            _customerRepository = customerRepository;
            _assas = assas;
            _orderRepository = orderRepository;
            _enrolled = enrolled;
        }
        private async Task<ResponseAssasPaymentDto> CreatePayment(CreatePaymentDto dto)
        {

            Customer customer = await _customerRepository.GetForUserId(dto.UserId);

            Order order = await _orderRepository.GetForId(dto.OrderId);

            PayAssasPaymentDto assasPaymentDto = null;

            if (dto.BillingType == "CREDIT_CARD")
            {
                 assasPaymentDto = new PayAssasPaymentDto
                {
                    Value = order.ItemValue,
                    BillingType = dto.BillingType,
                    InstallmentCount = dto.InstallmentCount,
                    DueDate = dto.DueDate,
                    Customer = customer.Id,
                    InstallmentValue = order.ItemValue / dto.InstallmentCount,
                    CreditCard = dto.CreditCard ?? null,
                    CreditCardHolderInfo = dto.CreditCardHolderInfo ?? null

                };

            } else if (dto.BillingType == "PIX")
            {
                 assasPaymentDto = new PayAssasPaymentDto
                {
                    Value = order.ItemValue,
                    BillingType = dto.BillingType,
                    DueDate = dto.DueDate,
                    Customer = customer.Id,

                };
            }

            ResponseAssasPaymentDto responseAssasPaymentDto;

            try {
                responseAssasPaymentDto = await _assas.CreatePayment(assasPaymentDto);

            }
            catch (HttpRequestException error)
            {
               throw new Exception("Erro ao comunicar com Asaas", error);
            }

            return responseAssasPaymentDto;
        }

        public async Task<ResponsePaymentCreditCardDto> PayPaymentCreditCard(CreatePaymentDto dto)
        {

            ResponseAssasPaymentDto responseAssasPaymentDto = await this.CreatePayment(dto);

            ResponsePaymentCreditCardDto responsePaymentDto = _mapping.Map<ResponsePaymentCreditCardDto>(responseAssasPaymentDto);

            Payment payment = new Payment
            {
                Value = responseAssasPaymentDto.Value,
                PaymentMethod = responseAssasPaymentDto.BillingType,
                AssasId = responseAssasPaymentDto.Id,
                OrderId = dto.OrderId,
                UserId = dto.UserId,
                PaymentDate = DateTime.UtcNow,

            };

            await _paymentRepository.Add(payment);
            
            Order order = await _orderRepository.GetForId(dto.OrderId);
            order.Status = "PAID";

            await _orderRepository.Update(order);

            CreateEnrolledDto createEnrolledDto = new CreateEnrolledDto
            {
                UserId = dto.UserId,
                DriverLincenseID = order.ItemId,
                
            };

            await _enrolled.CreateEnrolled(createEnrolledDto);
            
            return responsePaymentDto;
        }

        public async Task<ResponseQrCodePaymentDto> GetQrCodePayment(CreatePaymentDto dto)
        {

            ResponseAssasPaymentDto responseAssasPaymentDto = await this.CreatePayment(dto);

            ResponseQrPixAssasPayment responseQrPixAssasPayment = await _assas.CreateQrCodePix(responseAssasPaymentDto.Id);

            ResponseQrCodePaymentDto responseQrCodePaymentDto = _mapping.Map<ResponseQrCodePaymentDto>(responseQrPixAssasPayment);

            Payment payment = new Payment
            {
                Value = responseAssasPaymentDto.Value,
                PaymentMethod = responseAssasPaymentDto.BillingType,
                AssasId = responseAssasPaymentDto.Id,
                OrderId = dto.OrderId,
                UserId = dto.UserId,
                PaymentDate = DateTime.UtcNow,
                Status = responseAssasPaymentDto.Status

            };

            await _paymentRepository.Add(payment);

            return responseQrCodePaymentDto;


        }
    }
}
