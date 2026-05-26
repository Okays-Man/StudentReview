using StudentReview.DTOs;

namespace StudentReview.Services
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardDataAsync(CancellationToken cancellationToken = default);
    }
}