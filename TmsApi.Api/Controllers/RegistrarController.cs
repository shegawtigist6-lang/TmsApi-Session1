using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using TmsApi.Application.Interfaces;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Api.Controllers;
[ApiController]
[Route("api/registrar")]
public class RegistrarController(AppDbContext context) : ControllerBase
{
    // 1. Get count of active students with GPA >= 3.0
    [HttpGet("active-high-gpa-count")]
    public async Task<IActionResult> GetActiveHighGpaCount()
    {
        var count = await context.Students
            .Where(s => s.IsActive && s.GPA >= 3.0m)
            .CountAsync(); // Performs SELECT COUNT(*) at the SQL level
        return Ok(new { ActiveHighGpaCount = count });
    }

    // 2. Get courses ordered by enrollment count descending
    [HttpGet("courses-by-enrollment")]
    public async Task<IActionResult> GetCoursesByEnrollment()
    {
        var list = await context.Courses
            .Select(c => new
            {
                c.Title,
                EnrollmentCount = c.Enrollments.Count
            })
            .OrderByDescending(x => x.EnrollmentCount)
            .ToListAsync();
        return Ok(list);
    }

    // 3. Get average GPA per course
    [HttpGet("course-average-gpa")]
    public async Task<IActionResult> GetCourseAverageGpa()
    {
        var list = await context.Enrollments
            .GroupBy(e => e.Course.Title)
            .Select(g => new
            {
                Course = g.Key,
                AverageGPA = g.Average(e => e.Student.GPA)
            })
            .ToListAsync();
        return Ok(list);
    }

    // 4. Get students with no enrollments (Subquery Approach)
    [HttpGet("students-with-no-enrollments")]
    public async Task<IActionResult> GetStudentsWithNoEnrollments()
    {
        var list = await context.Students
            .Where(s => !s.Enrollments.Any())
            .Select(s => s.Name)
            .ToListAsync();
        return Ok(list);
    }

    // ==========================================
    // EXERCISE 9: NEW APIS ADDED BELOW
    // ==========================================

    // 1. Bulk Archive Enrollments before a specific date using ExecuteUpdateAsync
    [HttpPost("bulk-archive")]
    public async Task<IActionResult> BulkArchiveEnrollments([FromQuery] DateTime beforeDate)
    {
        var utcBeforeDate = DateTime.SpecifyKind(beforeDate, DateTimeKind.Utc);

        var rowsAffected = await context.Enrollments
            .Where(e => e.EnrolledAt < utcBeforeDate && !e.IsArchived)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.IsArchived, true));

        return Ok(new { message = $"Successfully archived {rowsAffected} enrollments." });
    }

    // 2. Soft-Delete a student by setting IsDeleted = true
    [HttpDelete("soft-delete/{id}")]
    public async Task<IActionResult> SoftDeleteStudent(int id)
    {
        var student = await context.Students.FindAsync(id);
        if (student == null) return NotFound();

        student.IsDeleted = true;
        await context.SaveChangesAsync();

        return Ok(new { message = $"Student with ID {id} has been soft-deleted." });
    }

    // 3. Get all students including soft-deleted ones using IgnoreQueryFilters
    [HttpGet("all-students-with-deleted")]
    public async Task<IActionResult> GetAllStudentsWithDeleted()
    {
        var students = await context.Students
            .IgnoreQueryFilters()
            .ToListAsync();

        return Ok(students);
    }
}