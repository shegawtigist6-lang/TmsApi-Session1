using TmsApi.Application.DTOs;
using TmsApi.Domain.Entities;

namespace TmsApi.Application.Interfaces;

public interface IEnrollmentService
{
    Task<bool> CancelEnrollmentAsync(int courseId, int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(int studentId, string courseCode, CancellationToken ct = default);
    Task AddAsync(Enrollment enrollment, CancellationToken ct = default);
    Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken ct = default);

    Task<IReadOnlyList<EnrollmentResponseDto>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct = default);
    Task<EnrollmentResponseDto?> GetByIdAsync(int courseId, int id, CancellationToken ct = default);
    Task<EnrollmentResponseDto?> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct = default);
    Task<EnrollmentResponseDto?> UpdateStatusAsync(int courseId, int id, UpdateEnrollmentRequest request, CancellationToken ct = default);
}