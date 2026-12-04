
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeRouteSA.Web.Data;
using SafeRouteSA.Web.Models;
using SafeRouteSA.Web.ViewModels;
using System.Diagnostics;

namespace SafeRouteSA.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // HOME PAGE - LIVE PLATFORM STATISTICS
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var counts = await _context.Incidents
                .AsNoTracking()
                .GroupBy(i => i.ApprovalStatus)
                .Select(g => new
                {
                    ApprovalStatus = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            var statistics = new HomeStatisticsViewModel
            {
                TotalReports = counts.Sum(x => x.Count),

                ApprovedReports = counts
                    .Where(x => x.ApprovalStatus ==
                        IncidentApprovalStatus.Approved)
                    .Sum(x => x.Count),

                PendingReports = counts
                    .Where(x => x.ApprovalStatus ==
                        IncidentApprovalStatus.Pending)
                    .Sum(x => x.Count),

                RejectedReports = counts
                    .Where(x => x.ApprovalStatus ==
                        IncidentApprovalStatus.Rejected)
                    .Sum(x => x.Count)
            };

            return View(statistics);
        }

        // ==========================================
        // PRIVACY PAGE
        // ==========================================
        public IActionResult Privacy()
        {
            return View();
        }

        // ==========================================
        // ERROR PAGE
        // ==========================================
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}

