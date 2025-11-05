using AutoEscola.Application.Dtos.DriverLicense;
using AutoEscola.Application.Dtos.Order;
using AutoEscola.Application.Interfaces;
using AutoEscola.Application.Services.Dtos;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Repository.Interfaces;
using AutoMapper;

namespace AutoEscola.Application.Services
{
    public class OrderServices : IOrder
    {

        private readonly IOrderRepository _repository;
        private readonly IDriverLincense _driverLincenseRepository;
        private readonly IMapper _mapping;

        public OrderServices(IOrderRepository repository, IMapper mappingProfile, IDriverLincense driverLincense)
        {
            _repository = repository;
            _mapping = mappingProfile;
            _driverLincenseRepository = driverLincense;
        }

        public async Task<ResponseOrderDto> Create(CreateOrderDto createOrderDto)
        {

            ResponseModel<ResponseDriverLicenseDto> driverLicense = await _driverLincenseRepository.GetForId(createOrderDto.ItemId);

            Order order = new Order
            {
                ItemValue = driverLicense.Data.Price,
                UserId = createOrderDto.UserId,
                ItemId = createOrderDto.ItemId,
                Status = "PENDING",
                DateCreated = DateOnly.FromDateTime(DateTime.UtcNow)

            };

            Order orderCreated = await _repository.Add(order);

            ResponseOrderDto orderResponse = _mapping.Map<ResponseOrderDto>(orderCreated);

            orderResponse.DriverLicense = driverLicense.Data;

            return orderResponse;

        }

        public async Task<ResponseOrderDto> Delete(Guid id)
        {
            var order = await _repository.Delete(id);

            var driverLicenseResponse = _mapping.Map<ResponseOrderDto>(order);

            return driverLicenseResponse;
        }

        public async Task<List<ResponseOrderDto>> GetAll()
        {
            var order = await _repository.GetAll();

            var orderResponse = _mapping.Map<List<ResponseOrderDto>>(order);

            return orderResponse;
        }

        public async Task<ResponseOrderDto> GetForId(Guid Id)
        {
            var order = await _repository.GetForId(Id);

            var orderResponse = _mapping.Map<ResponseOrderDto>(order);

            return orderResponse;
        }

        public async Task<ResponseOrderDto> Update(UpdateOrderDto orderUpdateDTO)
        {
            Order order = _mapping.Map<Order>(orderUpdateDTO);

            order = await _repository.Update(order);

            ResponseOrderDto orderResponse = _mapping.Map<ResponseOrderDto>(order);

            ResponseModel<ResponseDriverLicenseDto> driverLicense = await _driverLincenseRepository.GetForId(order.ItemId);

            orderResponse.DriverLicense = driverLicense.Data;


            return orderResponse;
        }
        public async Task<ResponseOrderDto> GetForUserIdAndCategory(Guid Id, string category)
        {
            var order = await _repository.GetForUserIdAndCategory(Id, category);

            if (order == null)
            {
                return null;
            }
            var orderResponse = _mapping.Map<ResponseOrderDto>(order);

            ResponseModel<ResponseDriverLicenseDto> driverLicense = await _driverLincenseRepository.GetForId(order.ItemId);

            orderResponse.DriverLicense = driverLicense.Data;

            return orderResponse;
        }
        public async Task<ResponseOrderDto> FindOrCreate(CreateOrderDto OrderCreateDTO)
        {
            ResponseOrderDto CreatedOrder;

            var recuperedOrder = await this.GetForUserIdAndCategory(OrderCreateDTO.UserId, OrderCreateDTO.ItemId);


            if (recuperedOrder == null)
            {
                CreatedOrder = await this.Create(OrderCreateDTO);
                return CreatedOrder;

            }
            return recuperedOrder;
        }
    }
}
