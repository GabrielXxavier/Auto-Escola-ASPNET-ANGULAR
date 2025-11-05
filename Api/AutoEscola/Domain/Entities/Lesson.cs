using System;
using System.Collections.Generic;

namespace AutoEscola.Domain.Models;

public partial class Lesson
{
    public Guid Id { get; set; }

    public DateOnly InitialDate { get; set; }

    public DateOnly? CompletionDate { get; set; }

    public DateOnly? TotalTime { get; set; }

    public Guid? Instructor { get; set; }

    public virtual User? InstructorNavigation { get; set; }

    public virtual ICollection<UserLesson> UserLessons { get; set; } = new List<UserLesson>();
}
