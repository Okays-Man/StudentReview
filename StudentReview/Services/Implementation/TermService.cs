using StudentReview.Caching;
using StudentReview.Data;
using StudentReview.DTOs;
using StudentReview.Models.Entities;
using StudentReview.Repositories.Interface;
using StudentReview.ViewModels;

namespace StudentReview.Services.Implementation
{
    public class TermService : ITermService
    {
        private readonly ITermRepository _termRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cache;

        public TermService(ITermRepository termRepo, IUnitOfWork unitOfWork, ICacheService cache)
        {
            _termRepo = termRepo;
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

        public async Task<IEnumerable<TermDto>> GetAllTermsAsync(CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.TermsList, async ct =>
            {
                var terms = await _termRepo.GetAllAsync(ct);
                return terms.Select(t => new TermDto(t.Id, t.Name)).ToList();
            }, TimeSpan.FromHours(2), null, cancellationToken) ?? new List<TermDto>();
        }

        public async Task<PagedList<TermDto>> GetPagedTermsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            string cacheKey = $"{CacheKeys.Prefix}{CacheKeys.TermsPagePrefix}{pageNumber}_{pageSize}";
            return await _cache.GetOrSetAsync(cacheKey, async ct =>
            {
                var paged = await _termRepo.GetPagedAllAsync(pageNumber, pageSize, ct);
                var dtos = paged.Items.Select(t => new TermDto(t.Id, t.Name)).ToList();
                return new PagedList<TermDto>(dtos, paged.TotalCount, paged.PageNumber, paged.PageSize);
            }, TimeSpan.FromHours(1), CacheKeys.TermsPagePrefix, cancellationToken) ?? new PagedList<TermDto>();
        }

        public async Task<TermDto?> GetTermByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.Term(id), async ct =>
            {
                var term = await _termRepo.GetByIdAsync(id, ct);
                if (term == null) return null;
                return new TermDto(term.Id, term.Name);
            }, TimeSpan.FromHours(2), CacheKeys.TermPrefix, cancellationToken);
        }

        public async Task CreateTermAsync(string name, CancellationToken cancellationToken = default)
        {
            var newTerm = new Term(Guid.NewGuid(), name);
            await _termRepo.AddAsync(newTerm, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await ClearTermCachesAsync(null, cancellationToken);
        }

        public async Task UpdateTermAsync(Guid id, string name, CancellationToken cancellationToken = default)
        {
            var existingTerm = await _termRepo.GetByIdAsync(id, cancellationToken);
            if (existingTerm == null) throw new KeyNotFoundException("Term record not found.");

            existingTerm.UpdateDetails(name);
            _termRepo.Update(existingTerm);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await ClearTermCachesAsync(id, cancellationToken);
        }

        public async Task DeleteTermAsync(Guid id, CancellationToken cancellationToken = default)
        {
            await _termRepo.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await ClearTermCachesAsync(id, cancellationToken);
        }

        public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
        {
            return await _termRepo.GetTotalCountAsync(cancellationToken);
        }

        private async Task ClearTermCachesAsync(Guid? id = null, CancellationToken cancellationToken = default)
        {
            var keys = new List<string>
            {
                CacheKeys.Prefix + CacheKeys.TermsList,
                CacheKeys.Prefix + CacheKeys.Dashboard
            };
            if (id.HasValue) keys.Add(CacheKeys.Prefix + CacheKeys.Term(id.Value));

            var prefixes = new List<string>
            {
                CacheKeys.TermsPagePrefix,
                CacheKeys.ResultsPagePrefix,
                CacheKeys.ResultPrefix
            };

            await _cache.RemoveMultipleAsync(keys, prefixes, cancellationToken);
        }
    }
}