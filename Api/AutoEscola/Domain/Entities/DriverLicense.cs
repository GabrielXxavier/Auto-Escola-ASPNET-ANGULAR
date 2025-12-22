using AutoEscola.Domain.Entities;
using AutoEscola.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace AutoEscola.Domain.Models;

public class DriverLicense
{
    public decimal Price { get; set; }

    public string Category { get; set; }

    public string Description { get; set; } = null!;

    public int TotalClassroomLesson { get; set; }

    public int TotalDrivingLesson { get; set; }

    public bool IsDeleted { get; set; } = false;

    public virtual ICollection<ClassDriving> Class { get; set; } = new List<ClassDriving>();

    public virtual ICollection<Enrolled> Enrolled { get; set; } = new List<Enrolled>();
}
