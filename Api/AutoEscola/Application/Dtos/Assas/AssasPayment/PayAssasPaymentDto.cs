using AutoEscola.Domain.Models;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace AutoEscola.Application.Dtos.Assas.AssasPayment
{
    public class PayAssasPaymentDto 
    {
        public string Customer { get; set; }

        public string? BillingType { get; set; } = "UNDEFINED";

        public decimal Value { get; set; }

        public DateTime? DueDate { get; set; }

        public int? InstallmentCount { get; set; } 
        
        public decimal? InstallmentValue { get; set; }

        public CreditCard? CreditCard { get; set; } = null;

        public CreditCardHolderInfo? CreditCardHolderInfo { get; set; } = null;
    }
}
