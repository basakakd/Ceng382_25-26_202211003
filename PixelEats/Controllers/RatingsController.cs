using Microsoft.AspNetCore.Mvc;
using PixelEats.Data;
using PixelEats.Models;
using Microsoft.EntityFrameworkCore;

namespace PixelEats.Controllers
{
    public class RatingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RatingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Create(int orderId, int menuItemId)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var userEmail = HttpContext.Session.GetString("UserEmail");

            if (role != "User")
                return RedirectToAction("Login", "Account");

            var order = _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.Id == orderId && o.UserEmail == userEmail);

            if (order == null || order.Status != "Completed")
                return RedirectToAction("Index", "Orders");

            var orderItem = order.OrderItems.FirstOrDefault(x => x.MenuItemId == menuItemId);

            if (orderItem == null)
                return RedirectToAction("Index", "Orders");

            var alreadyRated = _context.Ratings
                .Any(r => r.OrderId == orderId && r.MenuItemId == menuItemId && r.UserEmail == userEmail);

            if (alreadyRated)
                return RedirectToAction("Index", "Orders");

            ViewBag.OrderId = orderId;
            ViewBag.MenuItemId = menuItemId;
            ViewBag.MenuItemName = orderItem.MenuItemName;

            var menuItem = _context.MenuItems.FirstOrDefault(x => x.Id == menuItemId);
            ViewBag.CatererName = menuItem?.CatererName ?? "Unknown Caterer";

            return View();
        }

        [HttpPost]
        public IActionResult Create(Rating rating)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var userEmail = HttpContext.Session.GetString("UserEmail");

            if (role != "User")
                return RedirectToAction("Login", "Account");

            rating.UserEmail = userEmail ?? "Unknown";
            rating.CreatedAt = DateTime.Now;

            _context.Ratings.Add(rating);

            _context.Logs.Add(new Log
            {
                Action = "Rating Submitted",
                Details = $"{rating.UserEmail} rated menu item #{rating.MenuItemId}.",
                UserEmail = rating.UserEmail
            });

            _context.SaveChanges();

            return RedirectToAction("Index", "Orders");
        }
    }
}