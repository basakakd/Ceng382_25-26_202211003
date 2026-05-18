using Microsoft.AspNetCore.Mvc;
using PixelEats.Data;
using PixelEats.Models;

namespace PixelEats.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
                return RedirectToAction("Login", "Account");

            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.TotalCaterers = _context.Users.Count(x => x.Role == "Caterer");
            ViewBag.TotalOrders = _context.Orders.Count();
            ViewBag.TotalRevenue = _context.Orders.Sum(x => x.TotalPrice);
            ViewBag.TotalProducts = _context.MenuItems.Count();

            ViewBag.LatestLogs = _context.Logs
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToList();

            return View();
        }

        public IActionResult Users(string? search, string? roleFilter)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
                return RedirectToAction("Login", "Account");

            var users = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(x =>
                    x.Name.Contains(search) ||
                    x.Email.Contains(search) ||
                    x.City.Contains(search) ||
                    x.District.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(roleFilter))
            {
                users = users.Where(x => x.Role == roleFilter);
            }

            ViewBag.Search = search;
            ViewBag.RoleFilter = roleFilter;

            return View(users.OrderBy(x => x.Name).ToList());
        }

        [HttpPost]
        public IActionResult ChangeRole(int id, string newRole)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var adminEmail = HttpContext.Session.GetString("UserEmail");

            if (role != "Admin")
                return RedirectToAction("Login", "Account");

            var user = _context.Users.FirstOrDefault(x => x.Id == id);

            if (user == null)
                return RedirectToAction("Users");

            user.Role = newRole;

            _context.Logs.Add(new Log
            {
                Action = "User Role Updated",
                Details = $"{user.Email} role changed to {newRole}.",
                UserEmail = adminEmail ?? "Admin"
            });

            _context.SaveChanges();

            return RedirectToAction("Users");
        }

        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var adminEmail = HttpContext.Session.GetString("UserEmail");

            if (role != "Admin")
                return RedirectToAction("Login", "Account");

            var user = _context.Users.FirstOrDefault(x => x.Id == id);

            if (user == null)
                return RedirectToAction("Users");

            if (user.Email == adminEmail)
                return RedirectToAction("Users");

            var ratings = _context.Ratings.Where(x => x.UserEmail == user.Email).ToList();
            var orders = _context.Orders.Where(x => x.UserEmail == user.Email).ToList();

            _context.Ratings.RemoveRange(ratings);
            _context.Orders.RemoveRange(orders);

            _context.Logs.Add(new Log
            {
                Action = "User Deleted",
                Details = $"{user.Email} was deleted by admin.",
                UserEmail = adminEmail ?? "Admin"
            });

            _context.Users.Remove(user);
            _context.SaveChanges();

            return RedirectToAction("Users");
        }
    }
}