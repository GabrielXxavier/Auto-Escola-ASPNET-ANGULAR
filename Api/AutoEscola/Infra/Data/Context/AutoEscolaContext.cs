using System;
using System.Collections.Generic;
using AutoEscola.Domain.Models;
using Microsoft.EntityFrameworkCore;
using AutoEscola.Domain.Models;
using AutoEscola.Domain.Models.Enums;

namespace AutoEscola.Infra.Data.Context;

public partial class AutoEscolaContext : DbContext
{
    public AutoEscolaContext()
    {
    }

    public AutoEscolaContext(DbContextOptions<AutoEscolaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customer { get; set; }

    public virtual DbSet<DriverLicense> DriverLicenses { get; set; }

    public virtual DbSet<Enrolled> Enrolleds { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<User> User { get; set; }

    public virtual DbSet<UserLesson> UserLessons { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Database=Auto _Escola;Username=postgres;Password=1209");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
       

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("custumer_pkey");

            entity.ToTable("custumer");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Custumers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("custumer_user_id_fkey");
        });

        modelBuilder.Entity<DriverLicense>(entity =>
        {
            entity
                .HasKey(e => e.Category).HasName("driver_license_pkey");
            entity.ToTable("driver_license");
            entity.Property(e => e.Category).HasColumnName("category");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Price)
                .HasPrecision(19, 2)
                .HasColumnName("price");
            entity.Property(e => e.TotalClassroomLesson).HasColumnName("total_classroom_lesson");
            entity.Property(e => e.TotalDrivingLesson).HasColumnName("total_driving_lesson");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
        });

        modelBuilder.Entity<Enrolled>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("enrolled_pkey");

            entity.ToTable("enrolled");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CompletionDate).HasColumnName("completion_date");
            entity.Property(e => e.InitialDate).HasColumnName("initial_date");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.DriverLincenseID).HasColumnName("driver_license_id");

            entity.HasOne(d => d.DriverLicense).WithMany(p => p.Enrolled)
               .HasForeignKey(d => d.DriverLincenseID)
               .OnDelete(DeleteBehavior.ClientSetNull)
               .HasConstraintName("enrolled_driver_lincense_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Enrolleds)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("enrolled_user_id_fkey");
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("lesson_pkey");

            entity.ToTable("lesson");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CompletionDate).HasColumnName("completion_date");
            entity.Property(e => e.InitialDate).HasColumnName("initial_date");
            entity.Property(e => e.Instructor).HasColumnName("instructor");
            entity.Property(e => e.TotalTime).HasColumnName("total_time");

            entity.HasOne(d => d.InstructorNavigation).WithMany(p => p.Lessons)
                .HasForeignKey(d => d.Instructor)
                .HasConstraintName("lesson_instructor_fkey");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Order_pkey");

            entity.ToTable("order");  

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.DateCreated).HasColumnName("date_created");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.ItemValue).HasColumnName("item_value");

            entity.HasOne(o => o.User)
              .WithMany() 
              .HasForeignKey(o => o.UserId)
              .OnDelete(DeleteBehavior.ClientSetNull)
              .HasConstraintName("FK_Order_User");

            entity.HasOne(o => o.DriverLicense)  
             .WithMany()       
             .HasForeignKey(o => o.ItemId)    
             .HasPrincipalKey(dl => dl.Category)  
             .HasConstraintName("FK_Order_DriverLicense")
             .IsRequired();


        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("payment_pkey");

            entity.ToTable("payment");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Value)
                .HasPrecision(11, 2)
                .HasColumnName("value");
            entity.Property(e => e.InstallmentCount).HasColumnName("installment_count");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.PaymentDate).HasColumnName("paymentDate");
            entity.Property(e => e.PaymentMethod).HasColumnName("method");
            entity.Property(e => e.AssasId).HasColumnName("assas_id");
            entity.Property(e => e.Status).HasColumnName("status");


            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User)
              .WithMany(p => p.Payments)
              .HasForeignKey(d => d.UserId)
              .OnDelete(DeleteBehavior.ClientSetNull) 
              .HasConstraintName("fk_payment_user");

            entity.HasOne(d => d.Order).WithMany(p => p.Payments)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("payment_order_id_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("user");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Cpf).HasColumnName("cpf");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.Role)
             .HasColumnName("role")
             .HasColumnType("user_role")
             .HasConversion<string>(); 

            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
        });

        modelBuilder.Entity<UserLesson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_lesson_pkey");

            entity.ToTable("user_lesson");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CompletionViewDate).HasColumnName("completion_view_date");
            entity.Property(e => e.InitialViewDate).HasColumnName("initial_view_date");
            entity.Property(e => e.Lesson).HasColumnName("lesson");
            entity.Property(e => e.TotalTimeWatched).HasColumnName("total_time_watched");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.LessonNavigation).WithMany(p => p.UserLessons)
                .HasForeignKey(d => d.Lesson)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_lesson_lesson_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.UserLessons)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_lesson_user_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
