using Microsoft.EntityFrameworkCore;
using SUTask.Models;

namespace SUTask;

public class DBContext : DbContext
{
    public DBContext(DbContextOptions<DBContext> options) : base(options) {}
    public DbSet<Student> Students { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>()
            .Property(s => s.GPA)
            .HasColumnType("decimal(3, 2)");
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.StudentId)
            .IsUnique();
        
        base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Student>().HasData(new Student
                {
                    id = 1,
                    StudentId = 2021001,
                    FirstName = "Mohamed",
                    LastName = "Ali",
                    BirthDate = new DateOnly(2004, 6, 28),
                    Gender = "Male",
                    Major = "Computer Science",
                    EnrollmentDate = new DateOnly(2022, 9, 1),
                    GPA = 3.85m,
                    IsDeleted = false
                },
                new Student
                {
                    id = 2,
                    StudentId = 2021002,
                    FirstName = "Leen",
                    LastName = "Hassan",
                    BirthDate = new DateOnly(2005, 3, 15),
                    Gender = "Female",
                    Major = "Software Engineering",
                    EnrollmentDate = new DateOnly(2023, 2, 1),
                    GPA = 3.92m,
                    IsDeleted = false
                }
            );
    }
}