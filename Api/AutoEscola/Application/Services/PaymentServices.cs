using AutoEscola.Application.Dtos.Assas.AssasPayment;
using AutoEscola.Application.Dtos.Customer;
using AutoEscola.Application.Dtos.Enrolled;
using AutoEscola.Application.Dtos.Payment;
using AutoEscola.Application.Dtos.Student;
using AutoEscola.Application.Interfaces;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Repository;
using AutoEscola.Infra.Data.Repository.Interfaces;
using AutoEscola.Models;
using AutoMapper;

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
        private readonly IUser _userService;
        private readonly ICustomer _customerService;
        public PaymentServices(IPaymentRepository paymentRepository, IMapper mapping, IAssas assas, ICustomerRepository customerRepository, IEnrolled enrolled, IOrderRepository orderRepository, IUser userService, ICustomer customerService)
        {
            _mapping = mapping;
            _paymentRepository = paymentRepository;
            _customerRepository = customerRepository;
            _assas = assas;
            _orderRepository = orderRepository;
            _enrolled = enrolled;
            _userService = userService;
            _customerService = customerService;
        }
        public async Task<ResponsePaymentCreditCardDto> PayPaymentCreditCard(CreatePaymentDto dto)
        {

            ResponseAssasPaymentDto responseAssasPaymentDto; 

            responseAssasPaymentDto = await this.CreatePayment(dto);

            Payment payment = await RegisterInternalPayment(responseAssasPaymentDto, dto);

            Order order = await UpdateOrderStatus(dto.OrderId, "PAID");

            CreateEnrolledDto createEnrolledDto = new CreateEnrolledDto
            {
                UserId = dto.UserId,
                DriverLincenseID = order.ItemId,
                
            };


            await _enrolled.CreateEnrolled(createEnrolledDto);

            ResponsePaymentCreditCardDto responsePaymentDto = new ResponsePaymentCreditCardDto
            {
                Id = payment.Id,
                PaymentDate = payment.PaymentDate,
                Status = payment.Status
            };

            await this.UpdateUserRole(dto.UserId, "Student");

            return responsePaymentDto;
        }

        public async Task<ResponseQrCodePaymentDto> GetQrCodePayment(CreatePaymentDto dto)
        {

            ResponseAssasPaymentDto responseAssasPaymentDto = await this.CreatePayment(dto);

            ResponseQrPixAssasPayment responseQrPixAssasPayment = await _assas.CreateQrCodePix(responseAssasPaymentDto.Id);

            ResponseQrCodePaymentDto responseQrCodePaymentDto = _mapping.Map<ResponseQrCodePaymentDto>(responseQrPixAssasPayment);

            Payment payment = await RegisterInternalPayment(responseAssasPaymentDto, dto);

            return responseQrCodePaymentDto;


        }

        private async Task<ResponseAssasPaymentDto> CreatePayment(CreatePaymentDto dto)
        {

            Customer customer = await this.FindOrCreateCustomer(dto.UserId);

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

            }
            else if (dto.BillingType == "PIX")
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

            try
            {
                responseAssasPaymentDto = await _assas.CreatePayment(assasPaymentDto);

            }
            catch (HttpRequestException error)
            {
                throw new Exception("Erro ao comunicar com Asaas", error);
            }

            return responseAssasPaymentDto;
        }

        private async Task<Customer> FindOrCreateCustomer(Guid userId)
        {

            Customer customer  = await _customerRepository.GetForUserId(userId);

            if (customer == null)
            {
                CreateCustomerDto createCustomerDto = new CreateCustomerDto
                {
                    UserId = userId,
                };

                ResponseModel<CreatedCustomerDto> responseCustomerDto = await _customerService.Add(createCustomerDto);

                customer = new Customer
                {
                    Id = responseCustomerDto.Data.Id,
                    UserId = userId,

                };

            }

            return customer;

        }

        private async Task<Payment> RegisterInternalPayment(ResponseAssasPaymentDto dto, CreatePaymentDto request)
        {
            Payment payment = new Payment
            {
                Value = dto.Value,
                PaymentMethod = dto.BillingType,
                AssasId = dto.Id,
                OrderId = request.OrderId,
                UserId = request.UserId,
                PaymentDate = DateTime.Now,
            };

            Payment paymentCreated =  await _paymentRepository.Add(payment);

            return paymentCreated;        
                
        }

        private async Task<Order> UpdateOrderStatus(Guid orderId, string status)
        {
            var order = await _orderRepository.GetForId(orderId);
            order.Status = "PAID";
            await _orderRepository.Update(order);
            return order;
        }

        private async Task UpdateUserRole(Guid userId, string role)
        {

            UserUpdateDTO userUpdateDTO = new UserUpdateDTO
            {
                Id = userId,
                Role = role
            };

            await _userService.UpdateUser(userUpdateDTO);
        }

    }
}
