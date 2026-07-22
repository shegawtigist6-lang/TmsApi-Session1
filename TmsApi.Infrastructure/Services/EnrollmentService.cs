using Microsoft.EntityFrameworkCore;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using Microsoft.Extensions.Logging;
namespace TmsApi.Infrastructure.Services;
public class EnrollmentService(AppDbContext context, ILogger<EnrollmentService> logger) : IEnrollmentService
{
    // =========================================================================
    // GET SINGLE ENROLLMENT BY ID
    // =========================================================================
    public async Task<EnrollmentResponseDto?> GetByIdAsync(int courseId, int id, CancellationToken ct) =>
        await context.Enrollments
            .AsNoTracking()
            .Where(e => e.Id == id && e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(e.Id, e.CourseId, e.StudentId, e.EnrolledAt))
            .FirstOrDefaultAsync(ct);

    // =========================================================================
    // NEW METHOD - Added to satisfy Step 6 and complete Step 5 Verification
    // =========================================================================
    public async Task<List<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct)
    {
        // Fetches all enrollments for a specific course, tracking disabled for optimization
        return await context.Enrollments
            .AsNoTracking()
            .Where(e => e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(e.Id, e.CourseId, e.StudentId, e.EnrolledAt))
            .ToListAsync(ct);
    }

    // =========================================================================
    // CREATE NEW ENROLLMENT
    // =========================================================================
    public async Task<EnrollmentResponseDto> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct)
    {
        var enrollment = new Enrollment
        {
            CourseId = courseId,
            StudentId = request.StudentId,
            EnrolledAt = DateTime.UtcNow
        };

        context.Enrollments.Add(enrollment);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("Student {StudentId} enrolled into course {CourseId}", request.StudentId, courseId);

        return (await GetByIdAsync(courseId, enrollment.Id, ct))!;
    }

    // =========================================================================
    // UPDATE ENROLLMENT STATUS
    // =========================================================================
    public async Task<EnrollmentResponseDto?> UpdateStatusAsync(int courseId, int id, UpdateEnrollmentRequest request, CancellationToken ct)
    {
        var enrollment = await context.Enrollments.FirstOrDefaultAsync(e => e.Id == id && e.CourseId == courseId, ct);
        if (enrollment is null) return null;

        await context.SaveChangesAsync(ct);
        return new EnrollmentResponseDto(enrollment.Id, enrollment.CourseId, enrollment.StudentId, enrollment.EnrolledAt);
    }

    // =========================================================================
    // CANCEL OR REMOVE ENROLLMENT
    // =========================================================================
    public async Task<bool> CancelEnrollmentAsync(int courseId, int id, CancellationToken ct)
    {
        var enrollment = await context.Enrollments.FirstOrDefaultAsync(e => e.Id == id && e.CourseId == courseId, ct);
        if (enrollment is null) return false;

        context.Enrollments.Remove(enrollment);
        await context.SaveChangesAsync(ct);

        return true;
    }
    // New implementations for Session 7 Exercise 2 & CQRS
    public async Task<bool> ExistsAsync(int studentId, string courseCode, CancellationToken ct)
    {
        return await context.Enrollments
            .AnyAsync(e => e.StudentId == studentId && e.Course.Code == courseCode, ct);
    }

    public async Task AddAsync(Enrollment enrollment, CancellationToken ct)
    {
        context.Enrollments.Add(enrollment);
        await context.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken ct)
    {
        return await context.Enrollments
            .Include(e => e.Course)
            .Where(e => e.StudentId == studentId)
            .ToListAsync(ct);
    }

    public Task<EnrollmentResponseDto?> UpdateStatusAsync(int courseId, int id, object request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}