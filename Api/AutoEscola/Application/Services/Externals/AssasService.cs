using AutoEscola.Application.Dtos.Assas.AssasPayment;
using AutoEscola.Application.Dtos.Assas.AssasCustumer;

using AutoEscola.Application.Interfaces;
using Microsoft.OpenApi.Any;

namespace AutoEscola.Application.Services.Externals
{
    public class AssasService : IAssas
    {
        private readonly HttpClient _httpClient;

        public AssasService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseAssasCustomerDto> CreateCustomer(CreateAssasCustomerDto dto)
        {
            var httpResponse = await _httpClient.PostAsJsonAsync("customers", dto);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var error = await httpResponse.Content.ReadAsStringAsync();
                throw new Exception($"Erro Assas: {error}");
            }

            return await httpResponse.Content.ReadFromJsonAsync<ResponseAssasCustomerDto>();
        }
        public async Task<ResponseAssasPaymentDto> PayPayment(PayAssasPaymentDto payAssasPaymentDto)
        {
            var httpResponse = await _httpClient.PostAsJsonAsync("payments", payAssasPaymentDto);
            if (!httpResponse.IsSuccessStatusCode)
            {
                var error = await httpResponse.Content.ReadAsStringAsync();
                throw new Exception($"Erro Assas: {error}");
            }
            return await httpResponse.Content.ReadFromJsonAsync<ResponseAssasPaymentDto>();
        }

        public async Task<ResponseAssasPaymentDto> CreatePayment(PayAssasPaymentDto payAssasPaymentDto)
        {
            var httpResponse = await _httpClient.PostAsJsonAsync("payments", payAssasPaymentDto);
            if (!httpResponse.IsSuccessStatusCode)
            {
                var error = await httpResponse.Content.ReadAsStringAsync();
                throw new Exception($"Erro Assas: {error}");
            }
            return await httpResponse.Content.ReadFromJsonAsync<ResponseAssasPaymentDto>();

        }

        public async Task<ResponseQrPixAssasPayment> CreateQrCodePix(string paymentId)
        {
            var httpResponse = await _httpClient.GetAsync($"payments/{paymentId}/pixQrCode");
            if (!httpResponse.IsSuccessStatusCode)
            {
                var error = await httpResponse.Content.ReadAsStringAsync();
                throw new Exception($"Erro Assas: {error}");
            }
            return await httpResponse.Content.ReadFromJsonAsync<ResponseQrPixAssasPayment>();

        }
    }
}
