using System;
using System.Collections.Generic;

namespace AutoEscola.Models;

public partial class payment
{
    public Guid id { get; set; }

    public Guid order_id { get; set; }

    public int? installment_count { get; set; }

    public decimal amount { get; set; }

    public virtual order order { get; set; } = null!;
}
