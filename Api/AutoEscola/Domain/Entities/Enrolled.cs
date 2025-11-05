using System;
using System.Collections.Generic;

namespace AutoEscola.Domain.Models;

public partial class Enrolled
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string DriverLincenseID { get; set; }

    public DateOnly InitialDate { get; set; }

    public DateOnly? CompletionDate { get; set; }

    public virtual DriverLicense DriverLicense { get; set; } = null!;
    public virtual User User { get; set; } = null!;

}
