using System;
using System.Collections.Generic;

namespace AutoEscola.Models;

public partial class lesson
{
    public Guid id { get; set; }

    public DateTime initial_date { get; set; }

    public DateTime? completion_date { get; set; }

    public DateTime? total_time { get; set; }

    public Guid? instructor { get; set; }

    public virtual user? instructorNavigation { get; set; }

    public virtual ICollection<user_lesson> user_lessons { get; set; } = new List<user_lesson>();
}
