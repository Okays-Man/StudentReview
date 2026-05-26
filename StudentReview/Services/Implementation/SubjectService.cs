using StudentReview.Caching;
using StudentReview.Data;
using StudentReview.DTOs;
using StudentReview.Models.Entities;
using StudentReview.Repositories.Interface;
using StudentReview.ViewModels;

namespace StudentReview.Services.Implementation
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cache;

        public SubjectService(ISubjectRepository subjectRepo, IUnitOfWork unitOfWork, ICacheService cache)
        {
            _subjectRepo = subjectRepo;
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

        public async Task<IEnumerable<SubjectDto>> GetAllSubjectsAsync(CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.SubjectsList, async ct =>
            {
                var subjects = await _subjectRepo.GetAllAsync(ct);
                return subjects.Select(s => new SubjectDto(s.Id, s.Code, s.Name, s.FullMarks, s.PassMarks)).ToList();
            }, TimeSpan.FromHours(2), null, cancellationToken) ?? new List<SubjectDto>();
        }

        public async Task<PagedList<SubjectDto>> GetPagedSubjectsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            string cacheKey = $"{CacheKeys.Prefix}{CacheKeys.SubjectsPagePrefix}{pageNumber}_{pageSize}";
            return await _cache.GetOrSetAsync(cacheKey, async ct =>
            {
                var paged = await _subjectRepo.GetPagedAllAsync(pageNumber, pageSize, ct);
                var dtos = paged.Items.Select(s => new SubjectDto(s.Id, s.Code, s.Name, s.FullMarks, s.PassMarks)).ToList();
                return new PagedList<SubjectDto>(dtos, paged.TotalCount, paged.PageNumber, paged.PageSize);
            }, TimeSpan.FromHours(1), CacheKeys.SubjectsPagePrefix, cancellationToken) ?? new PagedList<SubjectDto>();
        }

        public async Task<SubjectDto?> GetSubjectByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.Subject(id), async ct =>
            {
                var subject = await _subjectRepo.GetByIdAsync(id, ct);
                if (subject == null) return null;
                return new SubjectDto(subject.Id, subject.Code, subject.Name, subject.FullMarks, subject.PassMarks);
            }, TimeSpan.FromHours(2), CacheKeys.SubjectPrefix, cancellationToken);
        }

        public async Task CreateSubjectAsync(CreateSubjectDto dto, CancellationToken cancellationToken = default)
        {
            var subject = new Subject(Guid.NewGuid(), dto.Code, dto.Name, dto.FullMarks, dto.PassMarks);
            await _subjectRepo.AddAsync(subject, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await ClearSubjectCachesAsync(null, cancellationToken);
        }

        public async Task UpdateSubjectAsync(Guid id, SubjectDto dto, CancellationToken cancellationToken = default)
        {
            var subject = await _subjectRepo.GetByIdAsync(id, cancellationToken);
            if (subject == null) throw new KeyNotFoundException("Subject record not found.");

            subject.UpdateDetails(dto.Code, dto.Name, dto.FullMarks, dto.PassMarks);
            _subjectRepo.Update(subject);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await ClearSubjectCachesAsync(id, cancellationToken);
        }

        public async Task DeleteSubjectAsync(Guid id, CancellationToken cancellationToken = default)
        {
            await _subjectRepo.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await ClearSubjectCachesAsync(id, cancellationToken);
        }

        public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
        {
            return await _subjectRepo.GetTotalCountAsync(cancellationToken);
        }

        private async Task ClearSubjectCachesAsync(Guid? id = null, CancellationToken cancellationToken = default)
        {
            var keys = new List<string>
            {
                CacheKeys.Prefix + CacheKeys.SubjectsList,
                CacheKeys.Prefix + CacheKeys.Dashboard
            };
            if (id.HasValue) keys.Add(CacheKeys.Prefix + CacheKeys.Subject(id.Value));

            var prefixes = new List<string>
            {
                CacheKeys.SubjectsPagePrefix,
                CacheKeys.ResultsPagePrefix,
                CacheKeys.ResultPrefix
            };

            await _cache.RemoveMultipleAsync(keys, prefixes, cancellationToken);
        }
    }
}