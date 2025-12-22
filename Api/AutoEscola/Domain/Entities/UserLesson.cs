using System;
using System.Collections.Generic;

namespace AutoEscola.Domain.Models;
public partial class UserLesson
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid Lesson { get; set; }

    public DateTime InitialViewDate { get; set; }

    public DateTime? CompletionViewDate { get; set; }

    public DateTime? TotalTimeWatched { get; set; }

    public virtual Lesson LessonNavigation { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
