namespace TmsApi.Application.DTOs;

public record EnrollmentResponseDto(
    int Id,
    int CourseId,
    int StudentId,
    DateTime EnrolledAt,
    string Status = "",
    string CourseTitle = "",
    string CourseCode = "",
    string StudentName = ""
);