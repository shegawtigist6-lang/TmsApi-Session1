using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using Asp.Versioning;
using MediatR;
using TmsApi.Application.Enrollments.Commands;
using TmsApi.Application.Enrollments.Queries;


namespace TmsApi.Api.Controllers;

[ApiController]
[Tags("Enrollments")]
[Produces("application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class EnrollmentsController(
    ICourseService courseService,
    IEnrollmentService enrollmentService,
    IMediator mediator) : ControllerBase
{
    // =========================================================================
    // GET ALL ENROLLMENTS FOR A COURSE (V1)
    // =========================================================================
    [HttpGet("api/courses/{courseId:int}/enrollments", Name = "ListCourseEnrollments")]
    [ApiVersion("1.0")]
    [ProducesResponseType(typeof(IReadOnlyList<EnrollmentResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("List enrolments for a course")]
    public async Task<IActionResult> GetEnrollments(int courseId, CancellationToken ct)
    {
        var course = await courseService.GetByIdAsync(courseId, ct);
        if (course is null) return NotFound();

        var enrollments = await enrollmentService.GetByCourseAsync(courseId, ct);
        return Ok(enrollments);
    }

    // =========================================================================
    // GET ENROLLMENT BY ID (V1)
    // =========================================================================
    [HttpGet("api/courses/{courseId:int}/enrollments/{id:int}", Name = nameof(GetEnrollment))]
    [ApiVersion("1.0")]
    [ProducesResponseType(typeof(EnrollmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("Get one enrolment for a course")]
    public async Task<ActionResult<EnrollmentResponseDto>> GetEnrollment(int courseId, int id, CancellationToken ct)
    {
        var enrollment = await enrollmentService.GetByIdAsync(courseId, id, ct);
        return enrollment is not null ? Ok(enrollment) : NotFound();
    }

    // =========================================================================
    // POST: ENROLL A STUDENT (V1)
    // =========================================================================
    [HttpPost("api/courses/{courseId:int}/enrollments")]
    [ApiVersion("1.0")]
    [ProducesResponseType(typeof(EnrollmentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [EndpointSummary("Enrol a student in a course")]
    public async Task<ActionResult<EnrollmentResponseDto>> EnrollStudent(int courseId, EnrollStudentRequest request, CancellationToken ct)
    {
        var course = await courseService.GetByIdAsync(courseId, ct);
        if (course is null) return NotFound();

        if (course.EnrollmentCount >= course.MaxCapacity)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Course is full",
                Detail = $"Course '{course.Title}' has reached its maximum capacity of {course.MaxCapacity}.",
                Status = StatusCodes.Status409Conflict
            });
        }

        var enrollment = await enrollmentService.CreateAsync(courseId, request, ct);
        return CreatedAtAction(nameof(GetEnrollment), new { courseId, id = enrollment.Id }, enrollment);
    }

    // =========================================================================
    // PUT: UPDATE ENROLLMENT STATUS (V1)
    // =========================================================================
    [HttpPut("api/courses/{courseId:int}/enrollments/{id:int}")]
    [ApiVersion("1.0")]
    [ProducesResponseType(typeof(EnrollmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("Update enrollment status")]
    public async Task<IActionResult> UpdateEnrollment(int courseId, int id, UpdateEnrollmentRequest request, CancellationToken ct)
    {
        var course = await courseService.GetByIdAsync(courseId, ct);
        if (course is null) return NotFound();

        var result = await enrollmentService.UpdateStatusAsync(courseId, id, request, ct);
        return result is not null ? Ok(result) : NotFound();
    }

    // =========================================================================
    // DELETE: CANCEL OR REMOVE ENROLLMENT (V1)
    // =========================================================================
    [HttpDelete("api/courses/{courseId:int}/enrollments/{id:int}")]
    [ApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("Cancel or delete enrollment")]
    public async Task<IActionResult> DeleteEnrollment(int courseId, int id, CancellationToken ct)
    {
        var course = await courseService.GetByIdAsync(courseId, ct);
        if (course is null) return NotFound();

        var deleted = await enrollmentService.CancelEnrollmentAsync(courseId, id, ct);
        return deleted ? NoContent() : NotFound();
    }

    // =========================================================================
    // CQRS V2 OPERATIONS (Step 9 Additions)
    // =========================================================================

    [HttpPost("api/v{version:apiVersion}/enrollments")]
    [ApiVersion("2.0")]
    public async Task<IActionResult> Enroll(
        EnrollStudentCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);

        if (result.IsSuccess)
        {
            var created = result.Value;
            return CreatedAtAction(
                nameof(GetSchedule),
                new { version = "2.0", studentId = created.StudentId },
                created);
        }

        var error = result.Error;

var status = error.Code?.Trim() switch
{
    "course_not_found" => StatusCodes.Status404NotFound,
    "course_full" or "already_enrolled" => StatusCodes.Status409Conflict,
    _ => StatusCodes.Status400BadRequest
};

        return Problem(
            statusCode: status,
            title: "Enrollment rejected",
            detail: error.Message,
            type: $"https://tms.local/errors/{error.Code}");
    }

    [HttpGet("api/v{version:apiVersion}/enrollments/{studentId}/schedule")]
    [ApiVersion("2.0")]
    public async Task<IActionResult> GetSchedule(
        int studentId, CancellationToken ct)
    {
        var schedule = await mediator.Send(
            new GetStudentScheduleQuery(studentId), ct);

        return Ok(schedule);
    }
}