using AutoEscola.Domain.Models.Enums;
using System;
using System.Collections.Generic;

namespace AutoEscola.Domain.Models;

public partial class Customer
{
    public string Id { get; set; } = null!;

    public Guid UserId { get; set; }

    public virtual User User { get; set; } = null!;

}
