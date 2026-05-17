using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PixelEats.Data;
using PixelEats.Models;
using PixelEats.Services;
using System.Text.Json;

namespace PixelEats.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;
        private readonly PdfService _pdfService;

        public CartController(ApplicationDbContext context, EmailService emailService, PdfService pdfService)
        {
            _context = context;
            _emailService = emailService;
            _pdfService = pdfService;
        }

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString("Cart");

            if (string.IsNullOrEmpty(cartJson))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
        }

        [HttpPost]
        public IActionResult AddToCart(
            int menuItemId,
            List<int>? removeOptionIds,
            int? drinkOptionId,
            List<int>? extraOptionIds)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "User")
                return RedirectToAction("Login", "Account");

            var menuItem = _context.MenuItems.FirstOrDefault(x => x.Id == menuItemId);

            if (menuItem == null)
                return RedirectToAction("UserHome", "Home");

            var selectedOptionIds = new List<int>();

            if (removeOptionIds != null)
                selectedOptionIds.AddRange(removeOptionIds);

            if (drinkOptionId.HasValue && drinkOptionId.Value != 0)
                selectedOptionIds.Add(drinkOptionId.Value);

            if (extraOptionIds != null)
                selectedOptionIds.AddRange(extraOptionIds);

            var selectedOptions = _context.MenuCustomizationOptions
                .Where(x => selectedOptionIds.Contains(x.Id) && x.MenuItemId == menuItemId)
                .ToList();

            var removedItems = selectedOptions
                .Where(x => x.OptionName.StartsWith("REMOVE:"))
                .Select(x => x.OptionName.Replace("REMOVE:", "").Trim())
                .ToList();

            var drinkChoice = selectedOptions
                .FirstOrDefault(x => x.OptionName.StartsWith("DRINK:"));

            var extraItems = selectedOptions
                .Where(x => x.OptionName.StartsWith("EXTRA:"))
                .Select(x => x.OptionName.Replace("EXTRA:", "").Trim())
                .ToList();

            var customizationParts = new List<string>();

            if (removedItems.Count > 0)
                customizationParts.Add("Removed: " + string.Join(", ", removedItems));

            if (drinkChoice != null)
                customizationParts.Add("Drink: " + drinkChoice.OptionName.Replace("DRINK:", "").Trim());

            if (extraItems.Count > 0)
                customizationParts.Add("Extras: " + string.Join(", ", extraItems));

            var customization = customizationParts.Count > 0
                ? string.Join(" | ", customizationParts)
                : "Standard";

            var customizationPrice = selectedOptions.Sum(x => x.ExtraPrice);

            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(x =>
                x.MenuItemId == menuItemId &&
                x.Customization == customization);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    MenuItemId = menuItem.Id,
                    Name = menuItem.Name,
                    Price = menuItem.Price,
                    Quantity = 1,
                    Customization = customization,
                    CustomizationPrice = customizationPrice
                });
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "User")
                return RedirectToAction("Login", "Account");

            return View(GetCart());
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int menuItemId, string customization, int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x =>
                x.MenuItemId == menuItemId &&
                x.Customization == customization);

            if (item != null)
            {
                if (quantity <= 0)
                    cart.Remove(item);
                else
                    item.Quantity = quantity;
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveItem(int menuItemId, string customization)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x =>
                x.MenuItemId == menuItemId &&
                x.Customization == customization);

            if (item != null)
                cart.Remove(item);

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        public IActionResult Payment()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "User")
                return RedirectToAction("Login", "Account");

            var cart = GetCart();

            if (cart.Count == 0)
                return RedirectToAction("Index");

            return View(cart);
        }

        [HttpPost]
        public IActionResult CompletePayment(string cardName, string cardNumber, string expiryDate, string cvv)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var userEmail = HttpContext.Session.GetString("UserEmail");

            if (role != "User")
                return RedirectToAction("Login", "Account");

            var cart = GetCart();

            if (cart.Count == 0)
                return RedirectToAction("Index");

            if (string.IsNullOrWhiteSpace(cardName) ||
                string.IsNullOrWhiteSpace(cardNumber) ||
                string.IsNullOrWhiteSpace(expiryDate) ||
                string.IsNullOrWhiteSpace(cvv) ||
                cardNumber.Length < 12 ||
                cvv.Length < 3)
            {
                ViewBag.Error = "Please enter valid card information.";
                return View("Payment", cart);
            }

            var order = new Order
            {
                UserEmail = userEmail ?? "Unknown User",
                TotalPrice = cart.Sum(x => x.LineTotal),
                Status = "Completed",
                CreatedAt = DateTime.Now
            };

            foreach (var cartItem in cart)
            {
                order.OrderItems.Add(new OrderItem
                {
                    MenuItemId = cartItem.MenuItemId,
                    MenuItemName = cartItem.Name,
                    UnitPrice = cartItem.Price,
                    Quantity = cartItem.Quantity,
                    Customization = cartItem.Customization,
                    CustomizationPrice = cartItem.CustomizationPrice,
                    LineTotal = cartItem.LineTotal
                });
            }

            _context.Orders.Add(order);
            _context.SaveChanges();

            _context.Logs.Add(new Log
            {
                Action = "Order Completed",
                Details = $"{userEmail} completed Order #{order.Id} with total ₺{order.TotalPrice}.",
                UserEmail = userEmail ?? "Unknown"
            });

            var orderDetails = string.Join("\n", order.OrderItems.Select(item =>
                $"- {item.MenuItemName} | Quantity: {item.Quantity} | Customization: {item.Customization} | Total: ₺{item.LineTotal}"
            ));

            var orderedMenuItemIds = order.OrderItems
                .Select(x => x.MenuItemId)
                .Distinct()
                .ToList();

            var caterers = _context.MenuItems
                .Where(m => orderedMenuItemIds.Contains(m.Id))
                .Select(m => m.CatererName)
                .Distinct()
                .ToList();

            foreach (var catererName in caterers)
            {
                var caterer = _context.Users.FirstOrDefault(x =>
                    x.Name == catererName &&
                    x.Role == "Caterer");

                if (caterer != null)
                {
                    _emailService.SendEmail(
                        caterer.Email,
                        "New PixelEats Order Received",
                        $"Hello {caterer.Name},\n\nA new order has been placed for your menus.\n\nOrder ID: {order.Id}\nCustomer: {userEmail}\nOrder Date: {order.CreatedAt:dd.MM.yyyy HH:mm}\nTotal Price: ₺{order.TotalPrice}\n\nItems:\n{orderDetails}\n\nPlease prepare the order.\n\nPixelEats"
                    );

                    _context.Logs.Add(new Log
                    {
                        Action = "Caterer Email Sent",
                        Details = $"New order notification email sent to {caterer.Email} for Order #{order.Id}.",
                        UserEmail = caterer.Email
                    });
                }
            }

            _emailService.SendEmail(
                userEmail ?? "unknown@gmail.com",
                "PixelEats Order Confirmation",
                $"Hello,\n\nYour PixelEats order has been completed successfully.\n\nOrder ID: {order.Id}\nOrder Date: {order.CreatedAt:dd.MM.yyyy HH:mm}\nStatus: {order.Status}\n\nItems:\n{orderDetails}\n\nTotal Price: ₺{order.TotalPrice}\n\nThank you for choosing PixelEats!"
            );

            _context.Logs.Add(new Log
            {
                Action = "Email Sent",
                Details = $"Order confirmation email sent for Order #{order.Id}.",
                UserEmail = userEmail ?? "Unknown"
            });

            _context.Logs.Add(new Log
            {
                Action = "Receipt Generated",
                Details = $"Receipt PDF is available for Order #{order.Id}.",
                UserEmail = userEmail ?? "Unknown"
            });

            _context.SaveChanges();

            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Success", new { id = order.Id });
        }

        public IActionResult Success(int id)
        {
            var order = _context.Orders
                .Include(x => x.OrderItems)
                .FirstOrDefault(x => x.Id == id);

            if (order == null)
                return RedirectToAction("UserHome", "Home");

            return View(order);
        }

        public IActionResult DownloadReceipt(int id)
        {
            var order = _context.Orders
                .Include(x => x.OrderItems)
                .FirstOrDefault(x => x.Id == id);

            if (order == null)
                return RedirectToAction("UserHome", "Home");

            var pdfBytes = _pdfService.GenerateReceipt(order);

            return File(
                pdfBytes,
                "application/pdf",
                $"PixelEats_Receipt_{id}.pdf"
            );
        }

        public IActionResult DownloadAgreement(int id)
        {
            var order = _context.Orders
                .Include(x => x.OrderItems)
                .FirstOrDefault(x => x.Id == id);

            if (order == null)
                return RedirectToAction("UserHome", "Home");

            var pdfBytes = _pdfService.GenerateAgreement(order);

            return File(
                pdfBytes,
                "application/pdf",
                $"PixelEats_Agreement_{id}.pdf"
            );
        }
    }
}