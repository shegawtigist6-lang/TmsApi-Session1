using System.Collections.Generic;
using TmsApi.Application.DTOs;
using TmsApi.Domain.Entities;

namespace TmsApi.Application.Interfaces;

public interface IEnrollmentService
{
    Task<EnrollmentResponseDto?> GetByIdAsync(int courseId, int id, CancellationToken cancellationToken);
    Task<EnrollmentResponseDto> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken cancellationToken);
    Task<List<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken cancellationToken);
    Task<EnrollmentResponseDto?> UpdateStatusAsync(int courseId, int id, object request, CancellationToken cancellationToken);
    Task<bool> CancelEnrollmentAsync(int courseId, int id, CancellationToken cancellationToken);

    // New additions for Session 7 Exercise 2
    Task<bool> ExistsAsync(int studentId, string courseCode, CancellationToken ct);
    Task AddAsync(Enrollment enrollment, CancellationToken ct);
    Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken ct);
}