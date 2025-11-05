using System;
using System.Collections.Generic;

namespace AutoEscola.Models;

public partial class user
{
    public Guid id { get; set; }

    public string name { get; set; } = null!;

    public string email { get; set; } = null!;

    public string password { get; set; } = null!;

    public bool is_deleted { get; set; }

    public string cpf { get; set; } = null!;

    public string phone { get; set; } = null!;

    public virtual ICollection<custumer> custumers { get; set; } = new List<custumer>();

    public virtual ICollection<enrolled> enrolleds { get; set; } = new List<enrolled>();

    public virtual ICollection<lesson> lessons { get; set; } = new List<lesson>();

    public virtual ICollection<user_lesson> user_lessons { get; set; } = new List<user_lesson>();
}
