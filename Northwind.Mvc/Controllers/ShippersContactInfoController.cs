using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Northwind.Mvc.Models;

namespace Northwind.Mvc.Controllers
{
    public class ShippersContactInfoController : Controller
    {
        private readonly NorthwindContext _context;

        public ShippersContactInfoController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: ShippersContactInfo
        public async Task<IActionResult> Index()
        {
            var northwindContext = _context.ShippersContactInfos.Include(s => s.Shipper);
            return View(await northwindContext.ToListAsync());
        }

        // GET: ShippersContactInfo/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shippersContactInfo = await _context.ShippersContactInfos
                .Include(s => s.Shipper)
                .FirstOrDefaultAsync(m => m.ContactInfoId == id);
            if (shippersContactInfo == null)
            {
                return NotFound();
            }

            return View(shippersContactInfo);
        }

        // GET: ShippersContactInfo/Create
        public IActionResult Create()
        {
            ViewData["ShipperId"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId");
            return View();
        }

        // POST: ShippersContactInfo/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContactInfoId,ShipperId,Email,Website,Phone,Address,City,Country,PostalCode")] ShippersContactInfo shippersContactInfo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(shippersContactInfo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ShipperId"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId", shippersContactInfo.ShipperId);
            return View(shippersContactInfo);
        }

        // GET: ShippersContactInfo/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shippersContactInfo = await _context.ShippersContactInfos.FindAsync(id);
            if (shippersContactInfo == null)
            {
                return NotFound();
            }
            ViewData["ShipperId"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId", shippersContactInfo.ShipperId);
            return View(shippersContactInfo);
        }

        // POST: ShippersContactInfo/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ContactInfoId,ShipperId,Email,Website,Phone,Address,City,Country,PostalCode")] ShippersContactInfo shippersContactInfo)
        {
            if (id != shippersContactInfo.ContactInfoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(shippersContactInfo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShippersContactInfoExists(shippersContactInfo.ContactInfoId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ShipperId"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId", shippersContactInfo.ShipperId);
            return View(shippersContactInfo);
        }

        // GET: ShippersContactInfo/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shippersContactInfo = await _context.ShippersContactInfos
                .Include(s => s.Shipper)
                .FirstOrDefaultAsync(m => m.ContactInfoId == id);
            if (shippersContactInfo == null)
            {
                return NotFound();
            }

            return View(shippersContactInfo);
        }

        // POST: ShippersContactInfo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shippersContactInfo = await _context.ShippersContactInfos.FindAsync(id);
            if (shippersContactInfo != null)
            {
                _context.ShippersContactInfos.Remove(shippersContactInfo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ShippersContactInfoExists(int id)
        {
            return _context.ShippersContactInfos.Any(e => e.ContactInfoId == id);
        }
    }
}
