using System;
using System.Collections.Generic;

namespace AutoEscola.Models;

public partial class user_lesson
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public Guid lesson { get; set; }

    public DateOnly initial_view_date { get; set; }

    public DateOnly? completion_view_date { get; set; }

    public DateOnly? total_time_watched { get; set; }

    public virtual lesson lessonNavigation { get; set; } = null!;

    public virtual user user { get; set; } = null!;
}
