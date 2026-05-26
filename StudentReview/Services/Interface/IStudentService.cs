using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentReview.DTOs;
using StudentReview.ViewModels;

namespace StudentReview.Services
{
    public interface IStudentService
    {
        Task<PagedList<StudentDto>> GetPagedStudentsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<IEnumerable<StudentDto>> GetAllStudentsAsync(CancellationToken cancellationToken = default);
        Task<StudentDto?> GetStudentByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task CreateStudentAsync(CreateStudentDto dto, CancellationToken cancellationToken = default);
        Task UpdateStudentAsync(Guid id, StudentDto dto, CancellationToken cancellationToken = default);
        Task DeleteStudentAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<ClassDto>> GetClassesAsync(CancellationToken cancellationToken = default);
        Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
    }
}