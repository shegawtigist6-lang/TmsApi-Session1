using Microsoft.AspNetCore.Mvc;

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradesController : ControllerBase
{
    public record GradePayload(int StudentId, int CourseId, decimal Score);

    [HttpPost]
    public async Task<IActionResult> PostGrade([FromBody] GradePayload payload)
    {
        // exhaustMapን ለመፈተሽ እንዲያመች የ 3 ሰከንድ መዘግየት (Delay) እንጨምራለን
        await Task.Delay(3000);

        return Ok(new
        {
            id = $"GR-{Guid.NewGuid().ToString()[..8].ToUpper()}",
            success = true
        });
    }
}