
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentReview.Models.Entities;
using StudentReview.ViewModels;

namespace StudentReview.Repositories.Interface
{
    public interface IClassRepository
    {
        Task<IEnumerable<Class>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<PagedList<Class>> GetPagedAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<Class?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(Class entity, CancellationToken cancellationToken = default);
        void Update(Class entity);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
    }
}

