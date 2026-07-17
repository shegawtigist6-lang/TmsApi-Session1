using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;

namespace TmsApi.Api.Controllers;
[ApiController]
[Route("api/students")]
[Tags("Students")]
[Produces("application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class StudentsController(IStudentService studentService) : ControllerBase
{
    // =========================================================================
    // GET ALL STUDENTS WITH PAGINATION
    // =========================================================================
    [HttpGet]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [EndpointSummary("List students with pagination")]
    [EndpointDescription("Returns a paginated list of all registered students in the TMS.")]
    public async Task<IActionResult> GetStudents([FromQuery] PagedRequest request, CancellationToken ct)
    {
        var result = await studentService.GetStudentsAsync(request, ct);
        return Ok(result);
    }

    // =========================================================================
    // GET STUDENT BY ID
    // =========================================================================
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("Get a student by ID")]
    [EndpointDescription("Returns specific student details. Returns 404 if the student does not exist.")]
    public async Task<IActionResult> GetStudentById(int id, CancellationToken ct)
    {
        var student = await studentService.GetByIdAsync(id, ct);
        return student is not null ? Ok(student) : NotFound();
    }

    // =========================================================================
    // REGISTER A NEW STUDENT
    // =========================================================================
    [HttpPost]
    [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [EndpointSummary("Register a new student")]
    [EndpointDescription("Creates a new student record in the training management system.")]
    public async Task<ActionResult<StudentResponseDto>> CreateStudent(CreateStudentRequest request, CancellationToken ct)
    {
        var result = await studentService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetStudentById), new { id = result.Id }, result);
    }

    // =========================================================================
    // UPDATE STUDENT DETAILS (PUT)
    // =========================================================================
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [EndpointSummary("Update student details")]
    [EndpointDescription("Updates the name and GPA of an existing student.")]
    public async Task<IActionResult> UpdateStudent(int id, UpdateStudentRequest request, CancellationToken ct)
    {
        var result = await studentService.UpdateAsync(id, request, ct);
        return result is not null ? Ok(result) : NotFound();
    }

    // ==================P=======================================================
    // DELETE A STUDENT (DELETE)
    // =========================================================================
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("Delete a student")]
    [EndpointDescription("Performs a soft delete on a student record using their ID.")]
    public async Task<IActionResult> DeleteStudent(int id, CancellationToken ct)
    {
        var deleted = await studentService.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}