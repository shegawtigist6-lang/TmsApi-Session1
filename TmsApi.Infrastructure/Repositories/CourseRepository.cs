using Microsoft.EntityFrameworkCore;
using TmsApi.Application.Courses.Commands;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence; 

namespace TmsApi.Infrastructure.Repositories;

public class CourseRepository(AppDbContext context) : ICourseRepository
{
    public async Task<Course?> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return await context.Courses
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Code == code, cancellationToken);
    }

    public async Task<List<Course>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Courses.ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(Course course, CancellationToken ct)
    {
        context.Courses.Update(course);
        await context.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(UpdateCourseCommand command, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}