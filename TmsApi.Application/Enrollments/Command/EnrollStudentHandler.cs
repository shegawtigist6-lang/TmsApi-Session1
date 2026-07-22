using MediatR;
using TmsApi.Application.Common;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;

namespace TmsApi.Application.Enrollments.Commands;

// Using a primary constructor to inject the required domain services
public class EnrollStudentHandler(
    IEnrollmentService enrollmentService,
    ICourseService courseService)
    : IRequestHandler<EnrollStudentCommand, Result<EnrollmentCreated, EnrollmentError>>
{
    public async Task<Result<EnrollmentCreated, EnrollmentError>> Handle(
        EnrollStudentCommand command, CancellationToken ct)
    {
        // 1. Check if the course exists in the database by its unique code
        var course = await courseService.GetByCodeAsync(command.CourseCode, ct);
        if (course is null)
        {
            return Result<EnrollmentCreated, EnrollmentError>.Failure(
                EnrollmentError.CourseNotFound(command.CourseCode));
        }

        // 2. Validate that the course has not reached its maximum capacity
        if (course.Enrollments.Count >= course.MaxCapacity)
        {
            return Result<EnrollmentCreated, EnrollmentError>.Failure(
                EnrollmentError.CourseFull(course.Title, course.MaxCapacity));
        }

        // 3. Ensure the student is not already registered for this exact course
        if (await enrollmentService.ExistsAsync(command.StudentId, command.CourseCode, ct))
        {
            return Result<EnrollmentCreated, EnrollmentError>.Failure(
                EnrollmentError.AlreadyEnrolled(command.StudentId, command.CourseCode));
        }

        // 4. If all business rules pass, initialize the new enrollment record
        var enrollment = new Enrollment
        {
            StudentId = command.StudentId,
            CourseId = course.Id,
            EnrolledAt = DateTime.UtcNow
        };

        // Persist the new enrollment to the database
        await enrollmentService.AddAsync(enrollment, ct);

        // 5. Return a strongly-typed success result containing the confirmation data
        return Result<EnrollmentCreated, EnrollmentError>.Success(
            new EnrollmentCreated(enrollment.Id, enrollment.StudentId, course.Code));
    }
}
