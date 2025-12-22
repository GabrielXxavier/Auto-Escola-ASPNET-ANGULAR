using AutoEscola.Api.Middlewars;
using AutoEscola.Application.Interfaces;
using AutoEscola.Application.Interfaces;
using AutoEscola.Application.Services;
using AutoEscola.Application.Services.Externals;
using AutoEscola.Infra.Caching;
using AutoEscola.Infra.Data.Context;
using AutoEscola.Infra.Data.Repository;
using AutoEscola.Infra.Data.Repository.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens.Experimental;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;
using static System.Net.WebRequestMethods;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IDriverLincense, DriverLicenseServices>();
builder.Services.AddScoped<IDriverLicenseRepository, DriverLicenseRepository>();

builder.Services.AddScoped<TokenService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUser, UserServices>();

builder.Services.AddScoped<IAuthUser, TokenService>();

builder.Services.AddScoped<ICustomer, CustomerServices>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

builder.Services.AddScoped<IOrder, OrderServices>();
builder.Services.AddScoped<IOrderRepository, OrderRespository>();


builder.Services.AddScoped<IPayment, PaymentServices>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

builder.Services.AddScoped<IEnrolled, EnrolledServices>();
builder.Services.AddScoped<IEnrolledRepository, EnrolledRepository>();

builder.Services.AddScoped<ICachingService, CachingService>();

builder.Services.AddScoped<IClassRepository, ClassRepository>();
builder.Services.AddScoped<IClass, ClassServices>();






builder.Services.AddHttpClient<IAssas, AssasService>(client =>
{
    client.BaseAddress = new Uri("https://api-sandbox.asaas.com/v3/");
    client.DefaultRequestHeaders.Add("access_token", "$aact_hmlg_000MzkwODA2MWY2OGM3MWRlMDU2NWM3MzJlNzZmNGZhZGY6OjQ2ODQwZDRhLWFjZTYtNDMyMS05ODk3LWNiNTBlYTZhOWFiMjo6JGFhY2hfMzg4NzFhN2QtODE2MS00NTc5LWJmYTItY2VhOTE2YjlmNzAz");
    client.DefaultRequestHeaders.Add("User-Agent", "AutoEscola/1.0");

});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<AutoEscolaContext>(options =>

    options.UseNpgsql("Server=localhost;Port=5432;Database=AutoEscolaVirada;User Id=postgres;Password=1209;")
        .EnableSensitiveDataLogging());

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.InstanceName = "instance";
    options.Configuration = "localhost:6379";
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .WithExposedHeaders("ReloadJwt", "Authorization");
        });
});

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "Jwt",
        In = ParameterLocation.Header
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("logitecredraagonacerfaleniphone12promax")
        ),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngular");

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.UseMiddleware<CheckRoleJwtMidleware>();

app.MapControllers();


app.Run();
