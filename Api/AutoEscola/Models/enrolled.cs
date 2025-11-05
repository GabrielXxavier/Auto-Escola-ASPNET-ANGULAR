using System;
using System.Collections.Generic;

namespace AutoEscola.Models;

public partial class enrolled
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public DateOnly initial_date { get; set; }

    public DateOnly? completion_date { get; set; }

    public virtual user user { get; set; } = null!;
}
