using Microsoft.EntityFrameworkCore;
using TmsApi.Infrastructure.Persistence; 
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities; 

namespace TmsApi.Infrastructure.Services;
public class StudentService(AppDbContext db) : IStudentService
{
    public async Task<object> GetStudentsAsync(PagedRequest request, CancellationToken ct)
    {
        var query = db.Students.AsNoTracking().Where(s => !s.IsDeleted);

        var totalCount = await query.CountAsync(ct);

        var pageSize = request.PageSize > 50 ? 50 : request.PageSize;
        var skip = (request.Page - 1) * pageSize;

        var items = await query
            .OrderBy(s => s.Id)
            .Skip(skip)
            .Take(pageSize)
            .Select(s => new StudentResponseDto(s.Id, s.Name, s.RegistrationNumber))
            .ToListAsync(ct);

        return new 
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = pageSize
        };
    }

    public async Task<StudentResponseDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await db.Students
            .AsNoTracking()
            .Where(s => s.Id == id && !s.IsDeleted)
            .Select(s => new StudentResponseDto(s.Id, s.Name, s.RegistrationNumber))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<StudentResponseDto> CreateAsync(CreateStudentRequest request, CancellationToken ct)
    {
        var student = new Student
        {
            Name = request.Name,
            RegistrationNumber = request.RegistrationNumber,
            GPA = request.GPA,
            IsActive = true,
            IsDeleted = false
        };

        db.Students.Add(student);
        await db.SaveChangesAsync(ct);

        return new StudentResponseDto(student.Id, student.Name, student.RegistrationNumber);
    }

    public async Task<StudentResponseDto?> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken ct)
    {
        var student = await db.Students.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, ct);
        if (student is null) return null;

        student.Name = request.Name;
        student.GPA = request.GPA;

        await db.SaveChangesAsync(ct);
        return new StudentResponseDto(student.Id, student.Name, student.RegistrationNumber);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var student = await db.Students.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, ct);
        if (student is null) return false;

        student.IsDeleted = true;

        await db.SaveChangesAsync(ct);
        return true;
    }
}