using Microsoft.AspNetCore.Mvc;
using PixelEats.Data;

namespace PixelEats.Controllers
{
    public class LogsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LogsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? search, string? actionType, int page = 1)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
                return RedirectToAction("Login", "Account");

            int pageSize = 10;

            var logsQuery = _context.Logs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                logsQuery = logsQuery.Where(x =>
                    x.UserEmail.Contains(search) ||
                    x.Details.Contains(search) ||
                    x.Action.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(actionType))
            {
                logsQuery = logsQuery.Where(x => x.Action == actionType);
            }

            var totalLogs = logsQuery.Count();
            var totalPages = (int)Math.Ceiling(totalLogs / (double)pageSize);

            if (page < 1)
                page = 1;

            if (totalPages > 0 && page > totalPages)
                page = totalPages;

            var logs = logsQuery
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Search = search;
            ViewBag.ActionType = actionType;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(logs);
        }
    }
}