using System;

namespace TmsApi.Domain.Entities;

public class Enrollment
{
    public int Id { get; set; }
    
    public int StudentId { get; set; }
    
    public int CourseId { get; set; }
    
    //  Approval/Pending 
    public string Status { get; set; } = "Pending"; // 'Pending', 'Approved', 'Rejected'
    
    // Nullable, as student may be currently enrolled without a grade yet
    public decimal? Grade { get; set; } 
    
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    // Added for Exercise 9 bulk archiving
    public bool IsArchived { get; set; } = false;

    // Navigation properties back to entities for relational integrity
    public Student Student { get; set; } = null!;
    
    public Course Course { get; set; } = null!;
}