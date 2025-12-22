using System;
using System.Collections.Generic;

namespace AutoEscola.Models;

public partial class enrolled
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public DateTime initial_date { get; set; }

    public DateTime? completion_date { get; set; }

    public virtual user user { get; set; } = null!;
}
