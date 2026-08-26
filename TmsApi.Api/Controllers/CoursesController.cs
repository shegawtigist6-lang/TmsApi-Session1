using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using Asp.Versioning;

namespace TmsApi.Api.Controllers;

[Authorize(Roles = "Instructor,Admin")]
[ApiController]
[Route("api/courses")]
[Route("api/v{version:apiVersion}/courses")]
[Tags("Courses")]
[Produces("application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class CoursesController(
    ICourseService courseService, 
    LinkGenerator linkGenerator,
    IAuthorizationService authorizationService) : ControllerBase
{
    // =========================================================================
    // GET ALL COURSES WITH PAGINATION
    // =========================================================================
    [HttpGet]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [ProducesResponseType(typeof(PagedResponse<CourseResponseDto>), StatusCodes.Status200OK)]
    [EndpointSummary("List courses with pagination")]
    [EndpointDescription("Returns a paginated, optionally filtered list of TMS courses. PageSize is capped at 50.")]
    public async Task<IActionResult> GetCourses([FromQuery] PagedRequest request, CancellationToken ct)
    {
        var result = await courseService.GetCoursesAsync(request, ct);
        return Ok(result);
    }

    // =========================================================================
    // GET COURSE BY ID WITH HATEOAS LINKS
    // =========================================================================
    [HttpGet("{id:int}")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("Get a course by ID")]
    [EndpointDescription("Returns course details with HATEOAS links. Returns 404 if the course does not exist.")]
    public async Task<IActionResult> GetCourseById(int id, CancellationToken ct)
    {
        var course = await courseService.GetByIdAsync(id, ct);
        if (course is null) return NotFound();

        var selfUrl = linkGenerator.GetPathByAction(
            HttpContext, 
            action: nameof(GetCourseById), 
            controller: "Courses", 
            values: new { id });
        
        var enrollmentsUrl = linkGenerator.GetPathByAction(
            HttpContext, 
            action: "GetEnrollments", 
            controller: "Enrollments", 
            values: new { courseId = id });

        var links = new List<LinkDto>
        {
            new LinkDto(selfUrl!, "self", "GET"),
            new LinkDto(selfUrl!, "update", "PUT"),
            new LinkDto(selfUrl!, "delete", "DELETE"),
            new LinkDto(enrollmentsUrl!, "enrollments", "GET")
        };

        if (course.EnrollmentCount < course.MaxCapacity)
        {
            links.Add(new LinkDto(enrollmentsUrl!, "enroll", "POST"));
        }

        var detailDto = new CourseDetailDto
        {
            Id = course.Id,
            Code = course.Code,
            Title = course.Title,
            MaxCapacity = course.MaxCapacity,
            EnrollmentCount = course.EnrollmentCount,
            Links = links
        };

        return Ok(detailDto);
    }

    // =========================================================================
    // CREATE COURSE WITH BUSINESS RULE CHECK
    // =========================================================================
    [HttpPost]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [ProducesResponseType(typeof(CourseResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [EndpointSummary("Create a new course")]
    [EndpointDescription("Creates a course with a unique code. Returns 409 if the course code already exists.")]
    public async Task<ActionResult<CourseResponseDto>> CreateCourse(CreateCourseRequest request, CancellationToken ct)
    {
        if (await courseService.CodeExistsAsync(request.Code, ct))
        {
            return Conflict(new ProblemDetails
            {
                Title = "Course code already exists",
                Detail = $"A course with code '{request.Code}' is already registered.",
                Status = StatusCodes.Status409Conflict
            });
        }

        var result = await courseService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetCourseById), new { id = result.Id }, result);
    }

    // =========================================================================
    // UPDATE COURSE (PUT) - WITH RESOURCE-BASED AUTHORIZATION
    // =========================================================================
    [HttpPut("{id:int}")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [ProducesResponseType(typeof(CourseResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [EndpointSummary("Update a course")]
    [EndpointDescription("Updates the title and maximum capacity of an existing course. Enforces ownership check.")]
    public async Task<IActionResult> UpdateCourse(int id, UpdateCourseRequest request, CancellationToken ct)
    {
        var course = await courseService.GetByIdAsync(id, ct);
        if (course is null) return NotFound();

        var authResult = await authorizationService.AuthorizeAsync(User, course, "CanEditCourse");
        if (!authResult.Succeeded)
        {
            return Forbid();
        }

        var result = await courseService.UpdateAsync(id, request, ct);
        return result is not null ? Ok(result) : NotFound();
    }

    // =========================================================================
    // DELETE COURSE (DELETE)
    // =========================================================================
    [HttpDelete("{id:int}")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [EndpointSummary("Delete a course")]
    [EndpointDescription("Removes a course permanently from the system.")]
    public async Task<IActionResult> DeleteCourse(int id, CancellationToken ct)
    {
        var course = await courseService.GetByIdAsync(id, ct);
        if (course is null) return NotFound();

        if (course.EnrollmentCount > 0)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Cannot delete course",
                Detail = "Cannot delete course: active student enrollments exist.",
                Status = StatusCodes.Status409Conflict
            });
        }

        var deleted = await courseService.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}