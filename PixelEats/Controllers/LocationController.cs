using Microsoft.AspNetCore.Mvc;
using PixelEats.Data;

namespace PixelEats.Controllers
{
    public class LocationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LocationController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetCities()
        {
            var cities = _context.Cities
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .ToList();

            return Json(cities);
        }

        [HttpGet]
        public IActionResult GetDistricts(int cityId)
        {
            var districts = _context.Districts
                .Where(x => x.CityId == cityId)
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .ToList();

            return Json(districts);
        }
    }
}