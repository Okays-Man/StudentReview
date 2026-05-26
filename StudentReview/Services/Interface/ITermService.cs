using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentReview.DTOs;
using StudentReview.ViewModels;

namespace StudentReview.Services
{
    public interface ITermService
    {
        Task<PagedList<TermDto>> GetPagedTermsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<IEnumerable<TermDto>> GetAllTermsAsync(CancellationToken cancellationToken = default);
        Task<TermDto?> GetTermByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task CreateTermAsync(string name, CancellationToken cancellationToken = default);
        Task UpdateTermAsync(Guid id, string name, CancellationToken cancellationToken = default);
        Task DeleteTermAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
    }
}