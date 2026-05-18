using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PixelEats.Models;
using PixelEats.Data;
using System.Text.Json;

namespace PixelEats.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    private double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        double earthRadiusKm = 6371;

        double dLat = (lat2 - lat1) * Math.PI / 180;
        double dLon = (lon2 - lon1) * Math.PI / 180;

        lat1 = lat1 * Math.PI / 180;
        lat2 = lat2 * Math.PI / 180;

        double a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Sin(dLon / 2) * Math.Sin(dLon / 2) *
            Math.Cos(lat1) * Math.Cos(lat2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return earthRadiusKm * c;
    }

    public IActionResult UserHome(string? city, string? district, string? search)
    {
        var role = HttpContext.Session.GetString("UserRole");
        var userEmail = HttpContext.Session.GetString("UserEmail");

        if (role != "User")
            return RedirectToAction("Login", "Account");

        var user = _context.Users.FirstOrDefault(x => x.Email == userEmail);

        if (user == null)
            return RedirectToAction("Login", "Account");

        var selectedCity = string.IsNullOrWhiteSpace(city) ? user.City : city;
        var selectedDistrict = string.IsNullOrWhiteSpace(district) ? user.District : district;

       var mapCaterers = _context.Users
            .Where(x =>
                x.Role == "Caterer" &&
                x.City == selectedCity)
            .ToList();

            var mealCaterers = mapCaterers;

            if (!string.IsNullOrWhiteSpace(selectedDistrict))
            {
                mealCaterers = mapCaterers
                    .Where(x => x.District == selectedDistrict)
                    .ToList();
            }
        var catererNames = mealCaterers.Select(x => x.Name).ToList();

        var menus = _context.MenuItems
            .Where(x => catererNames.Contains(x.CatererName))
            .ToList();

        var menuIds = menus.Select(x => x.Id).ToList();

        var customizationOptions = _context.MenuCustomizationOptions
            .Where(x => menuIds.Contains(x.MenuItemId))
            .ToList()
            .GroupBy(x => x.MenuItemId)
            .ToDictionary(g => g.Key, g => g.ToList());

        if (!string.IsNullOrWhiteSpace(search))
        {
            var lowerSearch = search.Trim().ToLower();


            var cityCatererNames = mapCaterers.Select(x => x.Name).ToList();

                menus = _context.MenuItems
                    .Where(x => cityCatererNames.Contains(x.CatererName))
                    .ToList();

                menuIds = menus.Select(x => x.Id).ToList();

                customizationOptions = _context.MenuCustomizationOptions
                    .Where(x => menuIds.Contains(x.MenuItemId))
                    .ToList()
                    .GroupBy(x => x.MenuItemId)
                    .ToDictionary(g => g.Key, g => g.ToList());
            menus = menus.Where(menu =>
                (menu.Name ?? "").ToLower().Contains(lowerSearch) ||
                (menu.Description ?? "").ToLower().Contains(lowerSearch) ||
                (menu.CatererName ?? "").ToLower().Contains(lowerSearch) ||
                (
                    customizationOptions.ContainsKey(menu.Id) &&
                    customizationOptions[menu.Id].Any(option =>
                        (option.OptionName ?? "").ToLower().Contains(lowerSearch))
                )
            ).ToList();

            ViewBag.Search = search;
            ViewBag.LocationMessage = menus.Count == 0
                ? $"No menu found for “{search}”."
                : $"Showing search results for “{search}”.";
        }
        else
        {
            ViewBag.LocationMessage = $"Showing restaurants in {selectedDistrict}, {selectedCity}.";
        }
        var ratings = _context.Ratings
            .GroupBy(x => x.MenuItemId)
            .ToDictionary(
                g => g.Key,
                g => g.Average(x => x.MenuItemRating)
            );

        ViewBag.MenuRatings = ratings;

        ViewBag.CustomizationOptions = customizationOptions;
        ViewBag.SelectedCity = selectedCity;
        ViewBag.SelectedDistrict = selectedDistrict;
        ViewBag.IsDistrictSelected = !string.IsNullOrWhiteSpace(selectedDistrict);
        ViewBag.CatererCount = mapCaterers.Count;
        foreach (var caterer in mapCaterers)
        {
            if (caterer.Latitude == 0 || caterer.Longitude == 0)
            {
                var coords = GetCoordinatesFromJson(caterer.City, caterer.District);

                caterer.Latitude = coords.latitude;
                caterer.Longitude = coords.longitude;
            }
        }
        ViewBag.Caterers = mapCaterers;

        return View(menus);
    }

    public IActionResult CatererDetails(string name)
    {
        var caterer = _context.Users
            .FirstOrDefault(x => x.Role == "Caterer" && x.Name == name);

        if (caterer == null)
            return RedirectToAction("UserHome");

        var menus = _context.MenuItems
            .Where(x => x.CatererName == caterer.Name)
            .ToList();

        var ratings = _context.Ratings
            .Where(x => x.CatererName == caterer.Name)
            .OrderByDescending(x => x.CreatedAt)
            .ToList();

        ViewBag.Menus = menus;
        ViewBag.Ratings = ratings;

        return View(caterer);
    }

    public IActionResult MenuDetails(int id)
    {
        var role = HttpContext.Session.GetString("UserRole");

        if (role != "User")
            return RedirectToAction("Login", "Account");

        var menu = _context.MenuItems.FirstOrDefault(x => x.Id == id);

        if (menu == null)
            return RedirectToAction("UserHome");

        var options = _context.MenuCustomizationOptions
            .Where(x => x.MenuItemId == id)
            .ToList();

        ViewBag.Options = options;

        return View(menu);
    }
    public IActionResult CatererDashboard()
    {
        var role = HttpContext.Session.GetString("UserRole");

        if (role != "Caterer")
            return RedirectToAction("Login", "Account");

        var catererName = HttpContext.Session.GetString("UserName");

        var items = _context.MenuItems
            .Where(x => x.CatererName == catererName)
            .ToList();

        var itemIds = items.Select(x => x.Id).ToList();

        var allOrderItems = _context.OrderItems
            .Where(x => itemIds.Contains(x.MenuItemId))
            .ToList();

        var totalSoldItems = allOrderItems.Sum(x => x.Quantity);
        var totalRevenue = allOrderItems.Sum(x => x.LineTotal);

        var averageRating = _context.Ratings
            .Where(x => x.CatererName == catererName)
            .Select(x => (double?)x.CatererRating)
            .Average() ?? 0;

        ViewBag.TotalProducts = items.Count;
        ViewBag.TotalSoldItems = totalSoldItems;
        ViewBag.TotalRevenue = totalRevenue;
        ViewBag.AverageRating = averageRating;

        return View(items);
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private (double latitude, double longitude) GetCoordinatesFromJson(string city, string district)
    {
        var jsonPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "data",
            "turkey-districts.json"
        );

        if (!System.IO.File.Exists(jsonPath))
            return (0, 0);

        var json = System.IO.File.ReadAllText(jsonPath);

        var cities = JsonSerializer.Deserialize<List<MapCityJson>>(json);

        var selectedCity = cities?
            .FirstOrDefault(x => x.name.Equals(city, StringComparison.OrdinalIgnoreCase));

        var selectedDistrict = selectedCity?.districts
            .FirstOrDefault(x => x.name.Equals(district, StringComparison.OrdinalIgnoreCase));

        if (selectedDistrict == null)
            return (0, 0);

        return (selectedDistrict.latitude, selectedDistrict.longitude);
    }

    public IActionResult Restaurants(string? city, string? district)
    {
        var role = HttpContext.Session.GetString("UserRole");

        if (role != "User")
            return RedirectToAction("Login", "Account");

        var userEmail = HttpContext.Session.GetString("UserEmail");
        var user = _context.Users.FirstOrDefault(x => x.Email == userEmail);

        if (user == null)
            return RedirectToAction("Login", "Account");

        var caterers = _context.Users
            .Where(x => x.Role == "Caterer")
            .ToList();

        if (!string.IsNullOrWhiteSpace(city))
            caterers = caterers.Where(x => x.City == city).ToList();

        if (!string.IsNullOrWhiteSpace(district))
            caterers = caterers.Where(x => x.District == district).ToList();

        caterers = caterers
        .OrderBy(c => CalculateDistanceKm(
            user.Latitude,
            user.Longitude,
            c.Latitude,
            c.Longitude
        ))
        .ToList();
            ViewBag.SelectedCity = city;
        ViewBag.SelectedDistrict = district;

        return View(caterers);
    }
}

public class MapCityJson
{
    public int id { get; set; }
    public string name { get; set; } = string.Empty;
    public List<MapDistrictJson> districts { get; set; } = new();
}

public class MapDistrictJson
{
    public int id { get; set; }
    public string name { get; set; } = string.Empty;
    public double latitude { get; set; }
    public double longitude { get; set; }
}