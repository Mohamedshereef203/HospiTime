using HospiTime.Models;
using Microsoft.EntityFrameworkCore;

namespace HospiTime.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
             : base(options) { }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "Dr. Ahmed Hassan", Specialty = "Cardiology", ImageUrl = "/images/ahmed.jpg" },
                new Doctor { Id = 2, Name = "Dr. Mona Youssef", Specialty = "Pediatrics", ImageUrl = "/images/mona.jpg" },
                new Doctor { Id = 3, Name = "Dr. Tarek Ali", Specialty = "Surgery", ImageUrl = "/images/tarek.jpg" }
            );
        }

    }
}
