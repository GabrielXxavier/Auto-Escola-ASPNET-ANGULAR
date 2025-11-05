using AutoEscola.Application.Dtos;
using AutoEscola.Application.Dtos.DriverLicense;
using AutoEscola.Application.Dtos.Order;
using AutoEscola.Application.Interfaces;
using AutoEscola.Domain.Models;
using Microsoft.AspNetCore.DataProtection.KeyManagement.Internal;
using Microsoft.AspNetCore.Mvc;

namespace AutoEscola.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : Controller
    {

        private readonly IOrder _service;

        private readonly IConfiguration _configuration;
        public OrderController(IOrder service, IConfiguration configuration)
        {
            _service = service;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> FindOrCreateOrder([FromBody] CreateOrderDto orderCreateDTO)
        {
            var order = await _service.FindOrCreate(orderCreateDTO);

            return Ok(new ResponseModel<ResponseOrderDto>
            {
                Data = order,
                Message = "Pedido Criado ou encontrado",
                Status = true
            });

        }

        [HttpPatch]
        public async Task<IActionResult> Update([FromBody] UpdateOrderDto orderUpdateDto)
        {

            var order =  await _service.Update(orderUpdateDto);

            return Ok(new ResponseModel<ResponseOrderDto>
            {
                Data = order,
                Message = "Pedido Atualizado com sucesso",
                Status = true
            });
        }
    }
}