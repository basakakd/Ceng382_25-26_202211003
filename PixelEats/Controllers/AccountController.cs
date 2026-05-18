using Microsoft.AspNetCore.Mvc;
using PixelEats.Data;
using PixelEats.Models;
using PixelEats.Helpers;
using PixelEats.Services;
using System;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;
using System.IO;

namespace PixelEats.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
            _emailService = new EmailService();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (user.Password.Length < 8)
            {
                ViewBag.Error = "Password must be at least 8 characters.";
                return View();
            }

            if (!user.Password.Any(char.IsUpper))
            {
                ViewBag.Error = "Password must contain at least one uppercase letter.";
                return View();
            }

            if (!user.Password.Any(char.IsDigit))
            {
                ViewBag.Error = "Password must contain at least one number.";
                return View();
            }

            if (!user.Password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                ViewBag.Error = "Password must contain at least one special character.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(user.City))
            {
                ViewBag.Error = "Please select a city.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(user.District))
            {
                ViewBag.Error = "Please select a district.";
                return View();
            }

            var jsonPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "data",
                "turkey-districts.json"
            );

            if (!System.IO.File.Exists(jsonPath))
            {
                ViewBag.Error = "Location data file could not be found.";
                return View();
            }

            var json = System.IO.File.ReadAllText(jsonPath);

            var cities = JsonSerializer.Deserialize<List<CityJson>>(json);

            var selectedCityJson = cities?
                .FirstOrDefault(c =>
                    c.name.Equals(user.City, StringComparison.OrdinalIgnoreCase));

            var selectedDistrictJson = selectedCityJson?.districts
                .FirstOrDefault(d =>
                    d.name.Equals(user.District, StringComparison.OrdinalIgnoreCase));

            if (selectedDistrictJson == null)
            {
                ViewBag.Error = "Selected district could not be found.";
                return View();
            }

            user.Address = $"{user.District}, {user.City}";
            user.Latitude = selectedDistrictJson.latitude;
            user.Longitude = selectedDistrictJson.longitude;

            user.Password = PasswordHelper.HashPassword(user.Password);

            var verificationCode = new Random().Next(100000, 999999).ToString();

            user.CreatedAt = DateTime.Now;
            user.IsEmailVerified = false;
            user.VerificationCode = verificationCode;

            user.Email = user.Email.Trim().ToLower();

            if (_context.Users.Any(x => x.Email.ToLower() == user.Email))
            {
                ViewBag.Error = "This email is already registered.";
                return View();
            }

            _context.Users.Add(user);

            _context.Logs.Add(new Log
            {
                Action = "User Registered",
                Details = $"{user.Email} created a new account with role {user.Role} in {user.Address}.",
                UserEmail = user.Email
            });

            _context.SaveChanges();
            _emailService.SendEmail(
                user.Email,
                "PixelEats Email Verification",
                $"Hello {user.Name},\n\nYour verification code is: {verificationCode}\n\nPixelEats Team 🍔"
            );

            return RedirectToAction("VerifyEmail", new { email = user.Email });
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var hashedPassword = PasswordHelper.HashPassword(password);

            var user = _context.Users
                .FirstOrDefault(u => u.Email == email && u.Password == hashedPassword);

            if (user != null)
            {
                if (user.CreatedAt >= new DateTime(2026, 5, 17) && !user.IsEmailVerified)
                {
                    ViewBag.Error = "Please verify your email before logging in.";
                    return View();
                }

                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserRole", user.Role);
                HttpContext.Session.SetString("UserName", user.Name);

                _context.Logs.Add(new Log
                {
                    Action = "Login Success",
                    Details = $"{user.Email} logged into the system as {user.Role}.",
                    UserEmail = user.Email
                });

                _context.SaveChanges();

                if (user.Role == "Caterer")
                    return RedirectToAction("CatererDashboard", "Home");

                if (user.Role == "Admin")
                    return RedirectToAction("Index", "Admin");

                return RedirectToAction("UserHome", "Home");
            }

            _context.Logs.Add(new Log
            {
                Action = "Login Failed",
                Details = $"Failed login attempt for {email}.",
                UserEmail = email
            });

            _context.SaveChanges();

            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == email);

            if (user == null)
            {
                ViewBag.Error = "No account found with this email.";
                return View();
            }

            var token = Guid.NewGuid().ToString();

            user.ResetPasswordToken = token;
            user.ResetPasswordTokenExpiry = DateTime.Now.AddMinutes(15);

            _context.SaveChanges();

            var resetLink =
                $"{Request.Scheme}://{Request.Host}/Account/ResetPassword?token={token}";

            var body =
                $@"Hello {user.Name},

                We received a password reset request for your PixelEats account.

                Click the link below to reset your password:

                {resetLink}

                This link will expire in 15 minutes.

                PixelEats Team 🍔";

            _emailService.SendEmail(
                user.Email,
                "PixelEats Password Reset",
                body
            );

            TempData["Success"] = "Password reset link sent to your email.";

            return RedirectToAction("Login");
        }

        public IActionResult VerifyEmail(string email)
        {
            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        public IActionResult VerifyEmail(string email, string code)
        {
            email = email.Trim().ToLower();
            code = code.Trim();

            var user = _context.Users
                .OrderByDescending(x => x.Id)
                .FirstOrDefault(x =>
                    x.Email.ToLower() == email &&
                    x.VerificationCode.Trim() == code);

            if (user == null)
            {
                ViewBag.Email = email;
                ViewBag.Error = "Invalid verification code.";
                return View();
            }

            user.IsEmailVerified = true;
            user.VerificationCode = "";

            _context.Logs.Add(new Log
            {
                Action = "Email Verified",
                Details = $"{user.Email} verified their email.",
                UserEmail = user.Email
            });

            _context.SaveChanges();

            TempData["Success"] = "Email verified successfully. Please login.";
            return RedirectToAction("Login");
        }
        public IActionResult ResetPassword(string token)
        {
            var user = _context.Users.FirstOrDefault(x =>
                x.ResetPasswordToken == token &&
                x.ResetPasswordTokenExpiry > DateTime.Now);

            if (user == null)
            {
                TempData["Error"] = "Invalid or expired reset link.";
                return RedirectToAction("Login");
            }

            ViewBag.Token = token;

            return View();
        }

        [HttpPost]
        public IActionResult ResetPassword(string token, string newPassword)
        {
            var user = _context.Users.FirstOrDefault(x =>
                x.ResetPasswordToken == token &&
                x.ResetPasswordTokenExpiry > DateTime.Now);

            if (user == null)
            {
                ViewBag.Error = "Invalid or expired reset link.";
                ViewBag.Token = token;
                return View();
            }

            if (newPassword.Length < 8)
            {
                ViewBag.Error = "Password must be at least 8 characters.";
                ViewBag.Token = token;
                return View();
            }

            if (!newPassword.Any(char.IsUpper))
            {
                ViewBag.Error = "Password must contain at least one uppercase letter.";
                ViewBag.Token = token;
                return View();
            }

            if (!newPassword.Any(char.IsDigit))
            {
                ViewBag.Error = "Password must contain at least one number.";
                ViewBag.Token = token;
                return View();
            }

            if (!newPassword.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                ViewBag.Error = "Password must contain at least one special character.";
                ViewBag.Token = token;
                return View();
            }

            user.Password = PasswordHelper.HashPassword(newPassword);
            user.ResetPasswordToken = null;
            user.ResetPasswordTokenExpiry = null;

            _context.Logs.Add(new Log
            {
                Action = "Password Reset",
                Details = $"{user.Email} reset their password.",
                UserEmail = user.Email
            });

            _context.SaveChanges();

            TempData["Success"] = "Password updated successfully. Please login.";

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            _context.Logs.Add(new Log
            {
                Action = "Logout",
                Details = $"{email} logged out.",
                UserEmail = email ?? "Unknown"
            });

            _context.SaveChanges();

            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }

    public class CityJson
    {
        public int id { get; set; }
        public string name { get; set; } = string.Empty;
        public List<DistrictJson> districts { get; set; } = new();
    }

    public class DistrictJson
    {
        public int id { get; set; }
        public string name { get; set; } = string.Empty;
        public double latitude { get; set; }
        public double longitude { get; set; }
    }

    
}