using MediatR;

namespace TmsApi.Application.Courses.Commands;

// Command record carrying the update payload and returning bool
public record UpdateCourseCommand(
    Guid Id,
    string Code,
    string Title,
    int MaxCapacity) : IRequest<bool>;