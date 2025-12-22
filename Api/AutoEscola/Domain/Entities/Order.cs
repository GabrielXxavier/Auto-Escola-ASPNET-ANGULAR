using AutoEscola.Domain.Models.Enums;
using System;
using System.Collections.Generic;

namespace AutoEscola.Domain.Models;

public partial class Order
{
    public Guid Id { get; set; }

    public DateTime? DateCreated { get; set; }

    public string Status { get; set; }

    public string ItemId { get; set; }

    public decimal ItemValue { get; set; }

    public Guid UserId { get; set; }

    public virtual User User { get; set; }

    public virtual DriverLicense DriverLicense { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
