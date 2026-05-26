using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentReview.DTOs;
using StudentReview.ViewModels;

namespace StudentReview.Services
{
    public interface IResultService
    {
        Task<PagedList<ResultDto>> GetResultsByTermAndClassPagedAsync(Guid termId, Guid classId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<ResultDto?> GetResultByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Guid> PublishResultAsync(CreateResultDto dto, CancellationToken cancellationToken = default);
        Task UpdateResultAsync(Guid id, EditResultDto dto, CancellationToken cancellationToken = default);
        Task DeleteResultAsync(Guid id, CancellationToken cancellationToken = default);
        Task RecalculateRanksAsync(Guid termId, Guid classId, CancellationToken cancellationToken = default);
        Task<List<TermDto>> GetTermsAsync(CancellationToken cancellationToken = default);
        Task<List<ClassDto>> GetClassesAsync(CancellationToken cancellationToken = default);
    }
}