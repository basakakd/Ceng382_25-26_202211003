using PixelEats.Data;
using PixelEats.Models;
using Microsoft.EntityFrameworkCore;
using PixelEats.Services;
using QuestPDF.Infrastructure;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=pixeleats.db"));

builder.Services.AddSession();
builder.Services.AddHttpClient();

builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<PdfService>();
builder.Services.AddScoped<GeocodingService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.Cities.Any())
    {
        var jsonPath = Path.Combine(
            app.Environment.WebRootPath,
            "data",
            "turkey-districts.json"
        );

        if (File.Exists(jsonPath))
        {
            var json = File.ReadAllText(jsonPath);

            var cityData = JsonSerializer.Deserialize<List<CitySeedDto>>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );

            if (cityData != null)
            {
                foreach (var cityItem in cityData)
                {
                    var city = new City
                    {
                        Name = cityItem.Name,
                        Districts = cityItem.Districts.Select(d => new District
                        {
                            Name = d.Name,
                            Latitude = 0,
                            Longitude = 0
                        }).ToList()
                    };

                    context.Cities.Add(city);
                }

                context.SaveChanges();
            }
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

public class CitySeedDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<DistrictSeedDto> Districts { get; set; } = new();
}

public class DistrictSeedDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
}