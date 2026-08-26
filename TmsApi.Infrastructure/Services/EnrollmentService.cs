using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Infrastructure.Services;

public class EnrollmentService(
    AppDbContext context,
    ILogger<EnrollmentService> logger) : IEnrollmentService
{
    public async Task<EnrollmentResponseDto?> GetByIdAsync(
     int courseId,
     int id,
     CancellationToken ct = default)
    {
        return await context.Enrollments
            .AsNoTracking()
            .Where(e => e.Id == id && e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.StudentId,
                e.EnrolledAt,
                e.Status,
                e.Course.Title,
                e.Course.Code,
                e.Student.Name))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<EnrollmentResponseDto>> GetAllAsync(
     CancellationToken ct = default)
    {
        return await context.Enrollments
            .AsNoTracking()
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.StudentId,
                e.EnrolledAt,
                e.Status,
                e.Course.Title,
                e.Course.Code,
                e.Student.Name))
            .ToListAsync(ct);
    }

    public async Task<EnrollmentResponseDto?> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct = default)
    {
        var enrollment = new Enrollment
        {
            CourseId = courseId,
            StudentId = request.StudentId,
            EnrolledAt = DateTime.UtcNow,
            Status = "Pending"
        };

        context.Enrollments.Add(enrollment);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("Student {StudentId} enrolled into course {CourseId}", request.StudentId, courseId);

        return await GetByIdAsync(courseId, enrollment.Id, ct);
    }

    public async Task<EnrollmentResponseDto?> UpdateStatusAsync(int courseId, int id, UpdateEnrollmentRequest request, CancellationToken ct = default)
    {
        var enrollment = await context.Enrollments
            .FirstOrDefaultAsync(e => e.Id == id && e.CourseId == courseId, ct);

        if (enrollment is null)
            return null;

        enrollment.Status = request.Status;

        await context.SaveChangesAsync(ct);

        // የተሟላውን የኮርስ እና የተማሪ መረጃ ይዞ እንዲመለስ GetByIdAsync እንጠቀማለን
        return await GetByIdAsync(courseId, id, ct);
    }

    public async Task<bool> CancelEnrollmentAsync(int courseId, int id, CancellationToken ct = default)
    {
        var enrollment = await context.Enrollments
            .FirstOrDefaultAsync(e => e.Id == id && e.CourseId == courseId, ct);

        if (enrollment is null)
            return false;

        context.Enrollments.Remove(enrollment);
        await context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> ExistsAsync(int studentId, string courseCode, CancellationToken ct = default)
    {
        return await context.Enrollments
            .AnyAsync(e => e.StudentId == studentId && e.Course.Code == courseCode, ct);
    }

    public async Task AddAsync(Enrollment enrollment, CancellationToken ct = default)
    {
        context.Enrollments.Add(enrollment);
        await context.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken ct = default)
    {
        return await context.Enrollments
            .Include(e => e.Course)
            .Where(e => e.StudentId == studentId)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<EnrollmentResponseDto>> GetByCourseAsync(
     int courseId,
     CancellationToken ct = default)
    {
        return await context.Enrollments
            .AsNoTracking()
            .Where(e => e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.StudentId,
                e.EnrolledAt,
                e.Status,
                e.Course.Title,
                e.Course.Code,
                e.Student.Name))
            .ToListAsync(ct);
    }
}