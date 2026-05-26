using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentReview.DTOs;
using StudentReview.ViewModels;

namespace StudentReview.Services
{
    public interface ISubjectService
    {
        Task<PagedList<SubjectDto>> GetPagedSubjectsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<IEnumerable<SubjectDto>> GetAllSubjectsAsync(CancellationToken cancellationToken = default);
        Task<SubjectDto?> GetSubjectByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task CreateSubjectAsync(CreateSubjectDto dto, CancellationToken cancellationToken = default);
        Task UpdateSubjectAsync(Guid id, SubjectDto dto, CancellationToken cancellationToken = default);
        Task DeleteSubjectAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
    }
}