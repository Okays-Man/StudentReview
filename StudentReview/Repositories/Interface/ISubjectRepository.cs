using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentReview.Models.Entities;
using StudentReview.ViewModels;

namespace StudentReview.Repositories.Interface
{
    public interface ISubjectRepository
    {
        Task<IEnumerable<Subject>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<PagedList<Subject>> GetPagedAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<Subject?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(Subject subject, CancellationToken cancellationToken = default);
        void Update(Subject subject);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
    }
}

