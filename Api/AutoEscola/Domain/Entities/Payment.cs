using AutoEscola.Domain.Models.Enums;
using System;
using System.Collections.Generic;

namespace AutoEscola.Domain.Models;

public partial class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid OrderId { get; set; }

    public string PaymentMethod { get; set; }

    public int? InstallmentCount { get; set; }

    public string AssasId { get; set; }

    public decimal Value { get; set; }

    public string Status { get; set; }

    public DateTime PaymentDate { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
