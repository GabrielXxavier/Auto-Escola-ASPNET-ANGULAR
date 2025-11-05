using AutoEscola.Application.Dtos.Order;
using AutoEscola.Application.Dtos.Payment;
using AutoEscola.Application.Interfaces;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Any;

namespace AutoEscola.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : Controller
    {

        private readonly IPayment _service;

        private readonly IConfiguration _configuration;

        private readonly IPaymentRepository _paymentRepository;
        public PaymentController(IPayment service, IConfiguration configuration, IPaymentRepository paymentRepository)
        {
            _service = service;
            _configuration = configuration;
            _paymentRepository = paymentRepository;
        }

        [HttpPost("CreditCard")]
        public async Task<IActionResult> PayPaymentCreditCard([FromBody] CreatePaymentDto createPaymentDto)
        {
            var order = await _service.PayPaymentCreditCard(createPaymentDto);

            return Ok(new ResponseModel<ResponsePaymentCreditCardDto>
            {
                Data = order,
                Message = "Pedido Criado ou encontrado",
                Status = true
            });

        }

        [HttpPost("QrCode")]
        public async Task<IActionResult> CreatePaymentQrCode([FromBody] CreatePaymentDto createPaymentDto)
        {
            var order = await _service.GetQrCodePayment(createPaymentDto);

            return Ok(new ResponseModel<ResponseQrCodePaymentDto>
            {
                Data = order,
                Message = "Pedido Criado ou encontrado",
                Status = true
            });

        }
        [HttpGet]
        public async Task<IActionResult> teste()
        {
            var order = await _paymentRepository.GetAll();

            return Ok(new ResponseModel<List<Payment>>
            {
                Data = order,
                Message = "Pedido Criado ou encontrado",
                Status = true
            });

        }

    }
}
