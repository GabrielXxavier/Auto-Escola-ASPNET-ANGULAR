using AutoEscola.Application.Dtos;
using AutoEscola.Application.Dtos.Assas.AssasPayment;
using AutoEscola.Application.Dtos.Customer;
using AutoEscola.Application.Dtos.DriverLicense;
using AutoEscola.Application.Dtos.Enrolled;
using AutoEscola.Application.Dtos.Order;
using AutoEscola.Application.Dtos.Payment;
using AutoEscola.Application.Dtos.Student;
using AutoEscola.Application.Services.Dtos;
using AutoEscola.Domain.Models;
using AutoEscola.Infra.Data.Repository;
using AutoMapper;
using System.Collections.Generic;

namespace AutoEscola.Application.Services.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {
            CreateMap<User, UserCreateDTO>().ReverseMap();
            CreateMap<User, UserResponseDTO>().ReverseMap();
            CreateMap<List<UserResponseDTO>, UserResponseDTO>().ReverseMap();
            CreateMap<User, UserUpdateDTO>().ReverseMap();
            CreateMap<UserUpdateDTO, UserResponseDTO > ().ReverseMap();


            CreateMap<DriverLicense, CreateDriverLicenseDTO>().ReverseMap();
            CreateMap<DriverLicense, ResponseDriverLicenseDto>().ReverseMap();
            CreateMap<List<ResponseDriverLicenseDto>, ResponseDriverLicenseDto>().ReverseMap();
            CreateMap<UpdateDriverLicenseDto, ResponseDriverLicenseDto>().ReverseMap();

            CreateMap<Customer, CreateCustomerDto>().ReverseMap();
            CreateMap<Customer, CreatedCustomerDto>().ReverseMap();
            CreateMap<Customer, ResponseCustomerDto>().ReverseMap();

            CreateMap<CreateOrderDto, Order>().ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.Now)));
            CreateMap<ResponseOrderDto, Order>().ReverseMap();
            CreateMap<UpdateOrderDto, Order>().ReverseMap();

            CreateMap<PayAssasPaymentDto, CreatePaymentDto>().ReverseMap();
            CreateMap<ResponseAssasPaymentDto, CreatePaymentDto>().ReverseMap();
            CreateMap<Payment, CreatePaymentDto>().ReverseMap();
            CreateMap<Payment, ResponseAssasPaymentDto>().ReverseMap();
            CreateMap<ResponseAssasPaymentDto, ResponsePaymentCreditCardDto>().ReverseMap();
            CreateMap<ResponseQrPixAssasPayment, ResponseQrCodePaymentDto>().ReverseMap();

            CreateMap<CreateEnrolledDto, Enrolled>().ReverseMap();
            CreateMap<ResponseEnrolledDto, Enrolled>().ReverseMap();
        }
    }
}
