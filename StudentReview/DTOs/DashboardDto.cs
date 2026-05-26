using StudentReview.DTOs;

public record DashboardDto(
    int TotalStudents,
    int TotalSubjects,
    int TotalResults,
    double AveragePassRate,
    List<RecentResultDto> RecentResults
);