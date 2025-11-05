using System;
using System.Collections.Generic;

namespace AutoEscola.Domain.Models;
public partial class UserLesson
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid Lesson { get; set; }

    public DateOnly InitialViewDate { get; set; }

    public DateOnly? CompletionViewDate { get; set; }

    public DateOnly? TotalTimeWatched { get; set; }

    public virtual Lesson LessonNavigation { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
