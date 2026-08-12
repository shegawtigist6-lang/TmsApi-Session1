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
    // =========================================================================
    // GET SINGLE ENROLLMENT BY ID
    // =========================================================================
    public async Task<EnrollmentResponseDto?> GetByIdAsync(
        int courseId,
        int id,
        CancellationToken ct)
    {
        return await context.Enrollments
            .AsNoTracking()
            .Where(e => e.Id == id && e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.StudentId,
                e.EnrolledAt))
            .FirstOrDefaultAsync(ct);
    }


    // =========================================================================
    // GET ALL ENROLLMENTS FOR A COURSE
    // =========================================================================
    public async Task<List<EnrollmentResponseDto>> GetByCourseAsync(
        int courseId,
        CancellationToken ct)
    {
        return await context.Enrollments
            .AsNoTracking()
            .Where(e => e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.StudentId,
                e.EnrolledAt))
            .ToListAsync(ct);
    }


    // =========================================================================
    // CREATE NEW ENROLLMENT
    // =========================================================================
    public async Task<EnrollmentResponseDto> CreateAsync(
        int courseId,
        EnrollStudentRequest request,
        CancellationToken ct)
    {
        var enrollment = new Enrollment
        {
            CourseId = courseId,
            StudentId = request.StudentId,
            EnrolledAt = DateTime.UtcNow
        };

        context.Enrollments.Add(enrollment);

        await context.SaveChangesAsync(ct);

        logger.LogInformation(
            "Student {StudentId} enrolled into course {CourseId}",
            request.StudentId,
            courseId);

        return (await GetByIdAsync(
            courseId,
            enrollment.Id,
            ct))!;
    }


    // =========================================================================
    // UPDATE ENROLLMENT
    // =========================================================================
    public async Task<EnrollmentResponseDto?> UpdateStatusAsync(
        int courseId,
        int id,
        UpdateEnrollmentRequest request,
        CancellationToken ct)
    {
        var enrollment = await context.Enrollments
            .FirstOrDefaultAsync(
                e => e.Id == id && e.CourseId == courseId,
                ct);

        if (enrollment is null)
            return null;

        /*
         * NOTE:
         * The current Enrollment entity does not contain a Status property.
         *
         * Therefore there is no enrollment.Status assignment here.
         *
         * The SignalR status notification is handled by
         * EnrollmentsController after this operation succeeds.
         */

        await context.SaveChangesAsync(ct);

        return new EnrollmentResponseDto(
            enrollment.Id,
            enrollment.CourseId,
            enrollment.StudentId,
            enrollment.EnrolledAt);
    }


    // =========================================================================
    // CANCEL OR REMOVE ENROLLMENT
    // =========================================================================
    public async Task<bool> CancelEnrollmentAsync(
        int courseId,
        int id,
        CancellationToken ct)
    {
        var enrollment = await context.Enrollments
            .FirstOrDefaultAsync(
                e => e.Id == id && e.CourseId == courseId,
                ct);

        if (enrollment is null)
            return false;

        context.Enrollments.Remove(enrollment);

        await context.SaveChangesAsync(ct);

        return true;
    }


    // =========================================================================
    // CHECK IF STUDENT IS ALREADY ENROLLED
    // =========================================================================
    public async Task<bool> ExistsAsync(
        int studentId,
        string courseCode,
        CancellationToken ct)
    {
        return await context.Enrollments
            .AnyAsync(
                e => e.StudentId == studentId &&
                     e.Course.Code == courseCode,
                ct);
    }


    // =========================================================================
    // ADD ENROLLMENT
    // =========================================================================
    public async Task AddAsync(
        Enrollment enrollment,
        CancellationToken ct)
    {
        context.Enrollments.Add(enrollment);

        await context.SaveChangesAsync(ct);
    }


    // =========================================================================
    // GET ENROLLMENTS BY STUDENT
    // =========================================================================
    public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(
        int studentId,
        CancellationToken ct)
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