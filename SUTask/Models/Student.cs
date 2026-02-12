using System.ComponentModel.DataAnnotations;

namespace SUTask.Models;

public class Student
{
    [Key]
    public int id { get; set; }
    [Required]
    public int StudentId { get; set; }
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string LastName { get; set; }
    [Required]
    public DateOnly BirthDate { get; set; }
    [Required]
    public string Gender { get; set; }
    public string Major { get; set; }
    
    public DateOnly EnrollmentDate { get; set; }
    [Range(0.0, 4.0)]
    public decimal GPA { get; set; }
    
    public bool IsDeleted { get; set; } = false;
}