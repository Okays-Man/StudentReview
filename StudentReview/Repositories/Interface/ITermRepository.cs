using StudentReview.Models.Entities;

using StudentReview.ViewModels;
namespace StudentReview.Repositories.Interface
{
    public interface ITermRepository
    {
        Task<IEnumerable<Term>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<PagedList<Term>> GetPagedAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<Term?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(Term entity, CancellationToken cancellationToken = default);
        void Update(Term entity);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
    }
}

