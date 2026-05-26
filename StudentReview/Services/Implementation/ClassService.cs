using StudentReview.Caching;
using StudentReview.Data;
using StudentReview.DTOs;
using StudentReview.Models.Entities;
using StudentReview.Repositories.Interface;
using StudentReview.ViewModels;

namespace StudentReview.Services.Implementation
{
    public class ClassService : IClassService
    {
        private readonly IClassRepository _classRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cache;

        public ClassService(IClassRepository classRepo, IUnitOfWork unitOfWork, ICacheService cache)
        {
            _classRepo = classRepo;
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

        public async Task<IEnumerable<ClassDto>> GetAllClassesAsync(CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.ClassesList, async ct =>
            {
                var classes = await _classRepo.GetAllAsync(ct);
                return classes.Select(c => new ClassDto(c.Id, c.Name)).ToList();
            }, TimeSpan.FromHours(2), null, cancellationToken) ?? new List<ClassDto>();
        }

        public async Task<PagedList<ClassDto>> GetPagedClassesAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            string cacheKey = $"{CacheKeys.Prefix}{CacheKeys.ClassesPagePrefix}{pageNumber}_{pageSize}";
            return await _cache.GetOrSetAsync(cacheKey, async ct =>
            {
                var paged = await _classRepo.GetPagedAllAsync(pageNumber, pageSize, ct);
                var dtos = paged.Items.Select(c => new ClassDto(c.Id, c.Name)).ToList();
                return new PagedList<ClassDto>(dtos, paged.TotalCount, paged.PageNumber, paged.PageSize);
            }, TimeSpan.FromHours(1), CacheKeys.ClassesPagePrefix, cancellationToken) ?? new PagedList<ClassDto>();
        }

        public async Task<ClassDto?> GetClassByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.Class(id), async ct =>
            {
                var cls = await _classRepo.GetByIdAsync(id, ct);
                if (cls == null) return null;
                return new ClassDto(cls.Id, cls.Name);
            }, TimeSpan.FromHours(2), CacheKeys.ClassPrefix, cancellationToken);
        }

        public async Task CreateClassAsync(string name, CancellationToken cancellationToken = default)
        {
            var newClass = new Class(Guid.NewGuid(), name);
            await _classRepo.AddAsync(newClass, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await ClearClassCachesAsync(null, cancellationToken);
        }

        public async Task UpdateClassAsync(Guid id, string name, CancellationToken cancellationToken = default)
        {
            var existingClass = await _classRepo.GetByIdAsync(id, cancellationToken);
            if (existingClass == null) throw new KeyNotFoundException("Class record not found.");

            existingClass.UpdateDetails(name);
            _classRepo.Update(existingClass);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await ClearClassCachesAsync(id, cancellationToken);
        }

        public async Task DeleteClassAsync(Guid id, CancellationToken cancellationToken = default)
        {
            await _classRepo.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await ClearClassCachesAsync(id, cancellationToken);
        }

        public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
        {
            return await _classRepo.GetTotalCountAsync(cancellationToken);
        }

        private async Task ClearClassCachesAsync(Guid? id = null, CancellationToken cancellationToken = default)
        {
            var keys = new List<string>
            {
                CacheKeys.Prefix + CacheKeys.ClassesList,
                CacheKeys.Prefix + CacheKeys.Dashboard,
                CacheKeys.Prefix + CacheKeys.StudentsList
            };
            if (id.HasValue) keys.Add(CacheKeys.Prefix + CacheKeys.Class(id.Value));

            var prefixes = new List<string>
            {
                CacheKeys.ClassesPagePrefix,
                CacheKeys.StudentsPagePrefix,
                CacheKeys.StudentPrefix,
                CacheKeys.ResultsPagePrefix,
                CacheKeys.ResultPrefix
            };

            await _cache.RemoveMultipleAsync(keys, prefixes, cancellationToken);
        }
    }
}