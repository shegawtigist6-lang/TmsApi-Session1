using MediatR;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Courses.Commands;

public class UpdateCourseCommandHandler(
    ICourseRepository repo,
    ICachedCourseService cachedService)
    : IRequestHandler<UpdateCourseCommand, bool>
{
    public async Task<bool> Handle(UpdateCourseCommand command, CancellationToken ct)
    {
        // 1. Update the record in the database
        await repo.UpdateAsync(command, ct);

        // 2. Invalidate stale course cache after write operation
        await cachedService.InvalidateCourseCacheAsync(ct);

        return true;
    }
}