using System;
using System.Collections.Generic;

namespace AutoEscola.Models;

public partial class order
{
    public Guid id { get; set; }

    public DateOnly date_created { get; set; }

    public virtual ICollection<payment> payments { get; set; } = new List<payment>();
}
