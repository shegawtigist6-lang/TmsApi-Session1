using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Application.Interfaces;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Api.Controllers;
[ApiController]
[Route("api/test")]
public class TestController(AppDbContext context) : ControllerBase
{
    [HttpGet("deferred")]
    public IActionResult TestDeferred()
    {
        Console.WriteLine("\n>>> STEP 1: Building the query object (no database contact)...");
        var query = context.Students.Where(s => s.GPA >= 3.0m);

        Console.WriteLine(">>> STEP 2: Appending a sorting clause...");
        var orderedQuery = query.OrderBy(s => s.Name);

        Console.WriteLine(">>> STEP 3: Materializing query into a C# List...");
        var results = orderedQuery.ToList(); 

        Console.WriteLine(">>> STEP 4: Materialization finished. List populated.\n");
        return Ok(results);
    }

    private static bool IsHonorRoll(decimal gpa) => gpa >= 3.5m;

    [HttpGet("translation-fail")]
    public IActionResult TestTranslationFail()
    {
        Console.WriteLine("\n>>> STEP 1: Running non-translatable query...");
        try
        {
            var students = context.Students
                .Where(s => IsHonorRoll(s.GPA)) 
                .ToList();
            return Ok(students);
        }
        catch (Exception ex)
        {
            Console.WriteLine($">>> EXCEPTION CAUGHT: {ex.Message}\n");
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpGet("paginated")]
    public async Task<IActionResult> GetPaginatedStudents([FromQuery] int page = 1, [FromQuery] int pageSize = 2)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 2;

        int skipCount = (page - 1) * pageSize;

        var students = await context.Students
            .OrderBy(s => s.Id)
            .Skip(skipCount)
            .Take(pageSize)
            .ToListAsync();

        return Ok(students);
    }
    
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboardData ([FromQuery] int page =1, CancellationToken cancellationToken = default)
    {
        const int pageSize = 20;
        if (page < 1 ) page = 1;
        //Todo 1: Stable sort by name, then apply server-side pagination
        var pagedStudents = await context.Students
        .OrderBy(s => s.Name) //Stable sort as required by the manual
      .Skip((page - 1) * pageSize)
      .Take(pageSize)
      .ToListAsync(cancellationToken);
      //Todo 2:Top 5 course by enrollment count (GroupBy and Aggreggate)
var topCourse = await context.Enrollments
 .GroupBy( e => new { e.CourseId, e.Course.Title}) //Grouping by course to get the Title
.Select(g => new
 { CourseTitle = g.Key.Title,
 EnrollmentCount =g.Count()//Datbase does the math (COUNT(*))
 })
 .OrderByDescending( c => c.EnrollmentCount) //Get tjhe most popularfirst
 .Take(5)
 .ToListAsync (cancellationToken);
 //Combine both result for the dashboard view
 return Ok ( new 
 { Currentpage=page,
 PageSize =pageSize,
 Students = pagedStudents,
 TopCourse = topCourse
 });
  }
 [HttpGet("nplusone-trap")]
public async Task<IActionResult> GetNPlusOneTrap(CancellationToken cancellationToken)
{
    var students = await context.Students.AsNoTracking().ToListAsync(cancellationToken);

    var result = new List<object>();

    foreach (var s in students)
    {
        var count = await context.Enrollments
            .AsNoTracking()
            .CountAsync(e => e.StudentId == s.Id, cancellationToken);

        result.Add(new
        {
            StudentName = s.Name,
            EnrollmentCount = count
        });
    }

    return Ok(result);
}
[HttpGet("nplusone-fixed")]
public async Task<IActionResult> GetNPlusOneFixed(CancellationToken cancellationToken)
{
    var report = await context.Students
        .AsNoTracking()
        .Select(s => new
        {
            StudentName = s.Name,
            EnrollmentCount = s.Enrollments.Count
        })
        .ToListAsync(cancellationToken);

    return Ok(report);
}


}