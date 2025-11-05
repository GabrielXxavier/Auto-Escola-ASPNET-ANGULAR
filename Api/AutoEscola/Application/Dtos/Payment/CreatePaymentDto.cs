using AutoEscola.Domain.Models;
using Microsoft.Identity.Client;

namespace AutoEscola.Application.Dtos.Payment;

public class CreatePaymentDto
{
    public Guid UserId { get; set; }
    
    public Guid OrderId { get; set; }

    public string? BillingType { get; set; } = "UNDEFINED";

    public DateTime DueDate { get; set; }

    public int InstallmentCount { get; set; }

    public CreditCard? CreditCard { get; set; } = null;

    public CreditCardHolderInfo? CreditCardHolderInfo { get; set; } = null;

}
