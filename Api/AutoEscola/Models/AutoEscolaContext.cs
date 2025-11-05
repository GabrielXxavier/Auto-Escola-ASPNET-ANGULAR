using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AutoEscola.Models;

public partial class AutoEscolaContext : DbContext
{
    public AutoEscolaContext()
    {
    }

    public AutoEscolaContext(DbContextOptions<AutoEscolaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<custumer> custumers { get; set; }

    public virtual DbSet<driver_license> driver_licenses { get; set; }

    public virtual DbSet<enrolled> enrolleds { get; set; }

    public virtual DbSet<lesson> lessons { get; set; }

    public virtual DbSet<order> orders { get; set; }

    public virtual DbSet<payment> payments { get; set; }

    public virtual DbSet<user> users { get; set; }

    public virtual DbSet<user_lesson> user_lessons { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Database=Auto _Escola;Username=postgres;Password=1209");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("category", new[] { "A", "B", "C", "D", "E", "AB", "AC" })
            .HasPostgresEnum("order_status", new[] { "finished", "opened", "completed" })
            .HasPostgresEnum("payment_method", new[] { "PIX", "CREDIT_CARD", "BOLETO" })
            .HasPostgresEnum("user_role", new[] { "Admin", "Student", "Teacher" });

        modelBuilder.Entity<custumer>(entity =>
        {
            entity.HasKey(e => e.id).HasName("custumer_pkey");

            entity.ToTable("custumer");

            entity.HasOne(d => d.user).WithMany(p => p.custumers)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("custumer_user_id_fkey");
        });

        modelBuilder.Entity<driver_license>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("driver_license");

            entity.Property(e => e.is_deleted).HasDefaultValue(false);
            entity.Property(e => e.price).HasPrecision(19, 2);
        });

        modelBuilder.Entity<enrolled>(entity =>
        {
            entity.HasKey(e => e.id).HasName("enrolled_pkey");

            entity.ToTable("enrolled");

            entity.Property(e => e.id).HasDefaultValueSql("gen_random_uuid()");

            entity.HasOne(d => d.user).WithMany(p => p.enrolleds)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("enrolled_user_id_fkey");
        });

        modelBuilder.Entity<lesson>(entity =>
        {
            entity.HasKey(e => e.id).HasName("lesson_pkey");

            entity.ToTable("lesson");

            entity.Property(e => e.id).HasDefaultValueSql("gen_random_uuid()");

            entity.HasOne(d => d.instructorNavigation).WithMany(p => p.lessons)
                .HasForeignKey(d => d.instructor)
                .HasConstraintName("lesson_instructor_fkey");
        });

        modelBuilder.Entity<order>(entity =>
        {
            entity.HasKey(e => e.id).HasName("Order_pkey");

            entity.ToTable("order");

            entity.Property(e => e.id).HasDefaultValueSql("gen_random_uuid()");
        });

        modelBuilder.Entity<payment>(entity =>
        {
            entity.HasKey(e => e.id).HasName("payment_pkey");

            entity.ToTable("payment");

            entity.Property(e => e.id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.amount).HasPrecision(11, 2);

            entity.HasOne(d => d.order).WithMany(p => p.payments)
                .HasForeignKey(d => d.order_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("payment_order_id_fkey");
        });

        modelBuilder.Entity<user>(entity =>
        {
            entity.HasKey(e => e.id).HasName("users_pkey");

            entity.ToTable("user");

            entity.Property(e => e.id).HasDefaultValueSql("gen_random_uuid()");
        });

        modelBuilder.Entity<user_lesson>(entity =>
        {
            entity.HasKey(e => e.id).HasName("user_lesson_pkey");

            entity.ToTable("user_lesson");

            entity.Property(e => e.id).HasDefaultValueSql("gen_random_uuid()");

            entity.HasOne(d => d.lessonNavigation).WithMany(p => p.user_lessons)
                .HasForeignKey(d => d.lesson)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_lesson_lesson_fkey");

            entity.HasOne(d => d.user).WithMany(p => p.user_lessons)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_lesson_user_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
