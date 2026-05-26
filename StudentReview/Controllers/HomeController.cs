using Microsoft.AspNetCore.Mvc;
using StudentReview.Services;
using StudentReview.ViewModels;
using System.Diagnostics;

namespace StudentReview.Controllers
{
    public class HomeController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public HomeController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            var dashboardData = await _dashboardService.GetDashboardDataAsync(cancellationToken);

            var model = new HomeDashboardViewModel
            {
                TotalStudents = dashboardData.TotalStudents,
                TotalSubjects = dashboardData.TotalSubjects,
                TotalResults = dashboardData.TotalResults,
                AveragePassRate = dashboardData.AveragePassRate,
                RecentResults = dashboardData.RecentResults.Select(r => new ResultListViewModel
                {
                    Id = r.Id,
                    StudentName = r.StudentName,
                    ClassName = r.ClassName,
                    TermName = r.TermName,
                    Percentage = r.Percentage,
                    IsPassed = r.IsPassed
                }).ToList()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }


        [Route("Home/Error/{statusCode?}")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode = null)
        {
            var model = new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier };

            ViewBag.StatusCode = statusCode;

            return View(model);
        }
    }
}