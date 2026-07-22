using Microsoft.EntityFrameworkCore;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;

namespace TmsApi.Infrastructure.Services;
public class CourseService(AppDbContext context, ILogger<CourseService> logger) : ICourseService
{
    // READ PATH: Retrieves a course and projects it directly to the response DTO
    public async Task<CourseResponseDto?> GetByIdAsync(int id, CancellationToken ct) =>
        await context.Courses
            .AsNoTracking()
            .Where(c => c.Id == id && !c.IsDeleted) // Updated: Added IsDeleted filter
            .Select(c => new CourseResponseDto(
                c.Id, 
                c.Code, 
                c.Title, 
                c.MaxCapacity, 
                c.Enrollments.Count))
            .FirstOrDefaultAsync(ct);

    // WRITE PATH: Maps request DTO to entity, saves to Postgres, and re-queries through GET projection
    public async Task<CourseResponseDto> CreateAsync(CreateCourseRequest request, CancellationToken ct)
    {
        var course = new Course
        {
            Code = request.Code,
            Title = request.Title,
            MaxCapacity = request.MaxCapacity,
            IsDeleted = false
        };

        context.Courses.Add(course);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("Created course {CourseId} ({Code})", course.Id, course.Code);

        return (await GetByIdAsync(course.Id, ct))!;
    }

    public Task<bool> CodeExistsAsync(string code, CancellationToken ct) =>
        context.Courses.AsNoTracking().AnyAsync(c => c.Code == code && !c.IsDeleted, ct);

    // PAGINATED PATH: Handles filtering, stable sorting, counting, and bounded selection
    public async Task<PagedResponse<CourseResponseDto>> GetCoursesAsync(PagedRequest request, CancellationToken ct)
    {
        // TODO 1: Start with a no-tracking IQueryable:
        IQueryable<Course> query = context.Courses.AsNoTracking().Where(c => !c.IsDeleted); // Updated: Added IsDeleted filter

        // TODO 2: If request.Search has a value, append a Where clause:
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(c => EF.Functions.ILike(c.Title, $"%{request.Search}%")
                                  || EF.Functions.ILike(c.Code, $"%{request.Search}%"));
        }

        // TODO 3: Count BEFORE paging:
        var totalCount = await query.CountAsync(ct);

        // TODO 4: Apply OrderBy, then Skip/Take, then Select projection.
        query = request.OrderBy switch
        {
            "Code" => request.Descending ? query.OrderByDescending(c => c.Code) : query.OrderBy(c => c.Code),
            "MaxCapacity" => request.Descending ? query.OrderByDescending(c => c.MaxCapacity) : query.OrderBy(c => c.MaxCapacity),
            _ => request.Descending ? query.OrderByDescending(c => c.Title) : query.OrderBy(c => c.Title)
        };

        // TODO 5: Materialise:
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new CourseResponseDto(c.Id, c.Code, c.Title, c.MaxCapacity, c.Enrollments.Count))
            .ToListAsync(ct);
// TODO 6: Return new PagedResponse using object initializer
        return new PagedResponse<CourseResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    // Added: Missing UpdateAsync method to satisfy ICourseService
    public async Task<CourseResponseDto?> UpdateAsync(int id, UpdateCourseRequest request, CancellationToken ct)
    {
        var course = await context.Courses.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);
        if (course is null) return null;

        course.Title = request.Title;
        course.MaxCapacity = request.MaxCapacity;

        await context.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    // Added: Missing DeleteAsync method to satisfy ICourseService
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var course = await context.Courses.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);
        if (course is null) return false;

        course.IsDeleted = true;
        await context.SaveChangesAsync(ct);

        return true;
    }
    // New implementation for Session 7 Exercise 2
    public async Task<Course?> GetByCodeAsync(string courseCode, CancellationToken ct)
    {
        return await context.Courses
            .FirstOrDefaultAsync(c => c.Code == courseCode, ct);
    }
}