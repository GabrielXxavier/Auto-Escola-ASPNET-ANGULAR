using System;
using System.Collections.Generic;

namespace AutoEscola.Models;

public partial class driver_license
{
    public decimal price { get; set; }

    public string description { get; set; } = null!;

    public int total_classroom_lesson { get; set; }

    public int total_driving_lesson { get; set; }

    public bool is_deleted { get; set; }
}
