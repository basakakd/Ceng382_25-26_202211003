using Microsoft.AspNetCore.Mvc;
using PixelEats.Data;
using PixelEats.Models;

namespace PixelEats.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public MenuController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Caterer")
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public IActionResult Create(
            MenuItem menuItem,
            IFormFile? imageFile,
            List<string> optionNames,
            List<double?> optionPrices)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var catererName = HttpContext.Session.GetString("UserName");
            var catererEmail = HttpContext.Session.GetString("UserEmail");

            if (role != "Caterer")
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(menuItem.Name))
            {
                ViewBag.Error = "Menu name is required.";
                return View(menuItem);
            }

            if (menuItem.Price <= 0)
            {
                ViewBag.Error = "Base price must be greater than 0.";
                return View(menuItem);
            }

            menuItem.CatererName = catererName ?? "Unknown Caterer";

            if (imageFile != null && imageFile.Length > 0)
            {
                menuItem.ImagePath = SaveImage(imageFile);
            }

            _context.MenuItems.Add(menuItem);
            _context.SaveChanges();

            SaveOptions(menuItem.Id, optionNames, optionPrices);

            _context.Logs.Add(new Log
            {
                Action = "Menu Package Added",
                Details = $"{menuItem.Name} menu package was added by {catererName ?? "Unknown Caterer"}.",
                UserEmail = catererEmail ?? "Unknown"
            });

            _context.SaveChanges();

            return RedirectToAction("CatererDashboard", "Home");
        }

        public IActionResult Edit(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var catererName = HttpContext.Session.GetString("UserName");

            if (role != "Caterer")
                return RedirectToAction("Login", "Account");

            var menuItem = _context.MenuItems
                .FirstOrDefault(x => x.Id == id && x.CatererName == catererName);

            if (menuItem == null)
                return RedirectToAction("CatererDashboard", "Home");

            ViewBag.Options = _context.MenuCustomizationOptions
                .Where(x => x.MenuItemId == id)
                .ToList();

            return View(menuItem);
        }

        [HttpPost]
        public IActionResult Edit(
            MenuItem menuItem,
            IFormFile? imageFile,
            List<string> optionNames,
            List<double?> optionPrices)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var catererName = HttpContext.Session.GetString("UserName");
            var catererEmail = HttpContext.Session.GetString("UserEmail");

            if (role != "Caterer")
                return RedirectToAction("Login", "Account");

            var existingItem = _context.MenuItems
                .FirstOrDefault(x => x.Id == menuItem.Id && x.CatererName == catererName);

            if (existingItem == null)
                return RedirectToAction("CatererDashboard", "Home");

            if (string.IsNullOrWhiteSpace(menuItem.Name))
            {
                ViewBag.Error = "Menu name is required.";
                ViewBag.Options = _context.MenuCustomizationOptions
                    .Where(x => x.MenuItemId == menuItem.Id)
                    .ToList();

                return View(menuItem);
            }

            if (menuItem.Price <= 0)
            {
                ViewBag.Error = "Base price must be greater than 0.";
                ViewBag.Options = _context.MenuCustomizationOptions
                    .Where(x => x.MenuItemId == menuItem.Id)
                    .ToList();

                return View(menuItem);
            }

            existingItem.Name = menuItem.Name;
            existingItem.Price = menuItem.Price;
            existingItem.Description = menuItem.Description;

            if (imageFile != null && imageFile.Length > 0)
            {
                existingItem.ImagePath = SaveImage(imageFile);
            }

            var oldOptions = _context.MenuCustomizationOptions
                .Where(x => x.MenuItemId == existingItem.Id)
                .ToList();

            _context.MenuCustomizationOptions.RemoveRange(oldOptions);

            SaveOptions(existingItem.Id, optionNames, optionPrices);

            _context.Logs.Add(new Log
            {
                Action = "Menu Package Updated",
                Details = $"{existingItem.Name} menu package was updated by {catererName}.",
                UserEmail = catererEmail ?? "Unknown"
            });

            _context.SaveChanges();

            return RedirectToAction("CatererDashboard", "Home");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var catererName = HttpContext.Session.GetString("UserName");
            var catererEmail = HttpContext.Session.GetString("UserEmail");

            if (role != "Caterer")
                return RedirectToAction("Login", "Account");

            var menuItem = _context.MenuItems
                .FirstOrDefault(x => x.Id == id && x.CatererName == catererName);

            if (menuItem == null)
                return RedirectToAction("CatererDashboard", "Home");

            var options = _context.MenuCustomizationOptions
                .Where(x => x.MenuItemId == id)
                .ToList();

            _context.MenuCustomizationOptions.RemoveRange(options);
            _context.MenuItems.Remove(menuItem);

            _context.Logs.Add(new Log
            {
                Action = "Menu Package Deleted",
                Details = $"{menuItem.Name} menu package was deleted by {catererName}.",
                UserEmail = catererEmail ?? "Unknown"
            });

            _context.SaveChanges();

            return RedirectToAction("CatererDashboard", "Home");
        }

        private string SaveImage(IFormFile imageFile)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName =
                Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);

            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }

            return "/uploads/" + uniqueFileName;
        }

        private void SaveOptions(
            int menuItemId,
            List<string> optionNames,
            List<double?> optionPrices)
        {
            if (optionNames == null)
                return;

            for (int i = 0; i < optionNames.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(optionNames[i]))
                {
                    _context.MenuCustomizationOptions.Add(new MenuCustomizationOption
                    {
                        MenuItemId = menuItemId,
                        OptionName = optionNames[i],
                        ExtraPrice = i < optionPrices.Count && optionPrices[i].HasValue
                            ? optionPrices[i]!.Value
                            : 0
                    });
                }
            }
        }
    }
}