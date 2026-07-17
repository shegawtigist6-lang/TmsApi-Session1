namespace TmsApi.Domain.Entities;

public class Student
{
    // Surrogate primary key - internal, used by foreign keys
    public int Id { get; set; }
    public bool IsDeleted { get; set; }
    // Natural key - human-readable (uniqueness configured in session 2)
    public required string RegistrationNumber { get; set; }

    public required string Name { get; set; }

    public decimal GPA { get; set; }

    public bool IsActive { get; set; } = true;
    public ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
    // Navigation property for many-to-many relationship
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}