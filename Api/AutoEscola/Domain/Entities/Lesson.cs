using AutoEscola.Domain.Entities;
using System;
using System.Collections.Generic;

namespace AutoEscola.Domain.Models;

public partial class Lesson
{
    public Guid Id { get; set; }

    public DateTime InitialDate { get; set; }

    public DateTime? CompletionDate { get; set; }

    public DateTime? TotalTime { get; set; }

    public Guid ClassId { get; set; }

    public Guid Instructor { get; set; }

    public virtual User? InstructorNavigation { get; set; }

    public virtual ClassDriving Class { get; set; } = null!;
    public virtual ICollection<UserLesson> UserLessons { get; set; } = new List<UserLesson>();
}
