using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.Interfaces;

namespace TmsApi.Api.Controllers.V2;

[ApiController]
[ApiExplorerSettings(GroupName = "v2")]
[Route("api/v{version:apiVersion}/courses")]
[ApiVersion("2.0")]
public class CoursesController(ICachedCourseService cachedService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCourses(CancellationToken ct = default)
    {
        var courses = await cachedService.GetAllCoursesAsync(ct);

        return Ok(new
        {
            data = courses,
            meta = new
            {
                totalCount = courses.Count
            },
            links = new
            {
                self = "/api/v2/courses",
                enroll = "/api/v2/enrollments"
            }
        });
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> GetCourseByCode(string code, CancellationToken ct = default)
    {
        var course = await cachedService.GetCourseAsync(code, ct);
        return Ok(course);
    }

    // Step 8: PUT Endpoint for Invalidation Test
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCourse(int id, CancellationToken ct = default)
    {
        // Cache Tag ን Invalidate ያደርጋል
        await cachedService.InvalidateCourseCacheAsync(ct);

        return Ok(new { message = $"Course {id} updated and cache invalidated successfully." });
    }
}