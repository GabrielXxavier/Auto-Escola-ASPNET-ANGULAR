using System;
using System.Collections.Generic;

namespace AutoEscola.Models;

public partial class lesson
{
    public Guid id { get; set; }

    public DateOnly initial_date { get; set; }

    public DateOnly? completion_date { get; set; }

    public DateOnly? total_time { get; set; }

    public Guid? instructor { get; set; }

    public virtual user? instructorNavigation { get; set; }

    public virtual ICollection<user_lesson> user_lessons { get; set; } = new List<user_lesson>();
}
