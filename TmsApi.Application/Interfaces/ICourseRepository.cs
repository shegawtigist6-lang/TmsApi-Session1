using TmsApi.Application.Courses.Commands;
using TmsApi.Domain.Entities; 

namespace TmsApi.Application.Interfaces;

public interface ICourseRepository
{
    Task<Course?> GetByCodeAsync(string code, CancellationToken cancellationToken);
    Task<List<Course>> GetAllAsync(CancellationToken cancellationToken);
Task UpdateAsync(UpdateCourseCommand command, CancellationToken ct);
}