using AspnetCoreMvcFull.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AspnetCoreMvcFull.Data
{
  public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
  {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<JobApplication> JobApplications { get; set; }
    public DbSet<Applicant> Applicants { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<JobApplication>(entity =>
      {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
        entity.Property(e => e.Description).IsRequired().HasMaxLength(2000);
        entity.Property(e => e.IsActive).HasDefaultValue(true);
        entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
      });

      modelBuilder.Entity<Applicant>(entity =>
      {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
        entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
        entity.Property(e => e.IdentityNumber).IsRequired().HasMaxLength(11);
        entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
        entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(15);
        entity.Property(e => e.Status).HasDefaultValue(ApplicantStatus.Pending);
        entity.Property(e => e.ApplicationDate).HasDefaultValueSql("GETDATE()");

        entity.HasIndex(e => e.IdentityNumber).IsUnique();

        entity.HasOne(a => a.JobApplication)
              .WithMany(j => j.Applicants)
              .HasForeignKey(a => a.JobApplicationId)
              .OnDelete(DeleteBehavior.Cascade);
      });

      // Seed data
      modelBuilder.Entity<JobApplication>().HasData(
          new JobApplication
          {
            Id = 1,
            Title = "Yazılım Geliştirici",
            Description = "Deneyimli .NET geliştirici aranmaktadır.",
            ApplicationDeadline = DateTime.Now.AddMonths(1),
            IsActive = true,
            CreatedDate = DateTime.Now
          }
      );
    }
  }
}
