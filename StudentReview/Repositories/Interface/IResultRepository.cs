using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentReview.DTOs;
using StudentReview.Models.Entities;
using StudentReview.ViewModels;

namespace StudentReview.Repositories.Interface
{
    public interface IResultRepository
    {
        Task<PagedList<ResultDto>> GetPagedResultsByTermAndClassAsync(Guid termId, Guid classId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<Result?> GetResultByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(Result result, CancellationToken cancellationToken = default);
        Task RecalculateRanksAsync(Guid termId, Guid classId, CancellationToken cancellationToken = default);
        void Update(Result result);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
        Task<double> GetAveragePassRateAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<RecentResultDto>> GetRecentResultsAsync(int count, CancellationToken cancellationToken = default);
        Task<List<Term>> GetTermsAsync(CancellationToken cancellationToken = default);
    }
}