namespace StudentReview.ViewModels
{
    public class HomeDashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalSubjects { get; set; }
        public int TotalResults { get; set; }
        public double AveragePassRate { get; set; }
        public List<ResultListViewModel> RecentResults { get; set; } = new();
    }
}