//using Microsoft.EntityFrameworkCore;
//using AutoEscola.Domain.Models;
//namespace AutoEscola.Infra.Data.Context
//{
//    public class AppDbContext : DbContext
//    {
//        public DbSet<User> User {  get; set; }
//        public DbSet<DriverLicense> DriverLicense { get; set; }
//        public DbSet<UserDriverLicense> UserDriverLicense { get; set; }


//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            base.OnModelCreating(modelBuilder);

//            modelBuilder.Entity<UserDriverLicense>(entity =>
//            {
//                entity.HasKey(u => new { u.UserId, u.DriverLicenseId });

//                entity.HasOne(u => u.User)
//                      .WithMany(u => u.UserDriverLicenses)
//                      .HasForeignKey(e => e.UserId);
//                modelBuilder.Entity<User>()
//                 .Property(u => u.Role)
//                 .HasConversion<string>() 
//                 .HasMaxLength(20);


//                entity.HasOne(e => e.DriverLicense)
//                      .WithMany(d => d.UserDriverLicenses)
//                      .HasForeignKey(e => e.DriverLicenseId);
//            });
//            modelBuilder.Entity<User>()
//            .Property(u => u.Role)
//            .HasConversion<string>() 
//            .HasMaxLength(20);
//        }
//        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
//        {
//        }

//    }
//}
