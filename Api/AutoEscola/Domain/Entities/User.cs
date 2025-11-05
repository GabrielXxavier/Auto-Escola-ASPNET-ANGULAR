using AutoEscola.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoEscola.Domain.Models;

public class User
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool? IsDeleted { get; set; } = false;

    public string Cpf {  get; set; } = null!;

    public string Role { get; set; } = "Student";

    public string Phone {  get; set; } = null!;

    public virtual ICollection<Customer> Custumers { get; set; } = new List<Customer>();

    public virtual ICollection<Enrolled> Enrolleds { get; set; } = new List<Enrolled>();

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();

    public virtual ICollection<UserLesson> UserLessons { get; set; } = new List<UserLesson>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
