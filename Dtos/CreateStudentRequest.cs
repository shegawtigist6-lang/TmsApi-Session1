using System.ComponentModel.DataAnnotations;

namespace TmsApi.Dtos;

public record CreateStudentRequest(
    [Required] string Name,
    [Required] string RegistrationNumber,
    [Range(0.0, 4.0)] decimal GPA
);

public record UpdateStudentRequest(
    [Required] string Name,
    [Range(0.0, 4.0)] decimal GPA
);