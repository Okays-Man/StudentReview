using StudentReview.Caching;
using StudentReview.DTOs;
using StudentReview.Repositories.Interface;

namespace StudentReview.Services.Implementation
{
    public class DashboardService : IDashboardService
    {
        private readonly IStudentRepository _studentRepo;
        private readonly ISubjectRepository _subjectRepo;
        private readonly IResultRepository _resultRepo;
        private readonly ICacheService _cache;

        public DashboardService(IStudentRepository studentRepo, ISubjectRepository subjectRepo, IResultRepository resultRepo, ICacheService cache)
        {
            _studentRepo = studentRepo;
            _subjectRepo = subjectRepo;
            _resultRepo = resultRepo;
            _cache = cache;
        }

        public async Task<DashboardDto> GetDashboardDataAsync(CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrSetAsync(CacheKeys.Prefix + CacheKeys.Dashboard, async ct =>
            {
                var recentResults = await _resultRepo.GetRecentResultsAsync(5, ct);
                return new DashboardDto(
                    await _studentRepo.GetTotalCountAsync(ct),
                    await _subjectRepo.GetTotalCountAsync(ct),
                    await _resultRepo.GetTotalCountAsync(ct),
                    await _resultRepo.GetAveragePassRateAsync(ct),
                    recentResults.ToList()
                );
            }, TimeSpan.FromMinutes(5), null, cancellationToken) ?? new DashboardDto(0, 0, 0, 0, new());
        }
    }
}