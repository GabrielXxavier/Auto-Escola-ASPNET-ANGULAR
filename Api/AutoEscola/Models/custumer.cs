using System;
using System.Collections.Generic;

namespace AutoEscola.Models;

public partial class custumer
{
    public string id { get; set; } = null!;

    public Guid user_id { get; set; }

    public bool? is_deleted { get; set; }

    public virtual user user { get; set; } = null!;
}
