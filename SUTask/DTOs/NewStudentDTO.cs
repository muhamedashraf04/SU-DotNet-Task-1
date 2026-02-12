namespace SUTask.DTOs;

public class NewStudentDTO
{
    public int StudentId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Major { get; set; } = string.Empty;
    public DateOnly EnrollmentDate { get; set; }
    public decimal GPA { get; set; }
}