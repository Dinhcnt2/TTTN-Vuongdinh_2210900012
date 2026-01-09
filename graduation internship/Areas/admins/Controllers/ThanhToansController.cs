using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using graduation_internship.Models;

namespace graduation_internship.Areas.admins.Controllers
{
    [Area("admins")]
    public class ThanhToansController : Controller
    {
        private readonly BookStoreOnlineContext _context;

        public ThanhToansController(BookStoreOnlineContext context)
        {
            _context = context;
        }

        // GET: admins/ThanhToans
        public async Task<IActionResult> Index()
        {
            var bookStoreOnlineContext = _context.ThanhToans.Include(t => t.DonHang);
            return View(await bookStoreOnlineContext.ToListAsync());
        }

        // GET: admins/ThanhToans/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thanhToan = await _context.ThanhToans
                .Include(t => t.DonHang)
                .FirstOrDefaultAsync(m => m.ThanhToanId == id);
            if (thanhToan == null)
            {
                return NotFound();
            }

            return View(thanhToan);
        }

        // GET: admins/ThanhToans/Create
        public IActionResult Create()
        {
            ViewData["DonHangId"] = new SelectList(_context.DonHangs, "DonHangId", "DonHangId");
            return View();
        }

        // POST: admins/ThanhToans/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ThanhToanId,DonHangId,PhuongThuc,TrangThai,NgayThanhToan")] ThanhToan thanhToan)
        {
            if (ModelState.IsValid)
            {
                _context.Add(thanhToan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DonHangId"] = new SelectList(_context.DonHangs, "DonHangId", "DonHangId", thanhToan.DonHangId);
            return View(thanhToan);
        }

        // GET: admins/ThanhToans/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thanhToan = await _context.ThanhToans.FindAsync(id);
            if (thanhToan == null)
            {
                return NotFound();
            }
            ViewData["DonHangId"] = new SelectList(_context.DonHangs, "DonHangId", "DonHangId", thanhToan.DonHangId);
            return View(thanhToan);
        }

        // POST: admins/ThanhToans/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ThanhToanId,DonHangId,PhuongThuc,TrangThai,NgayThanhToan")] ThanhToan thanhToan)
        {
            if (id != thanhToan.ThanhToanId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(thanhToan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ThanhToanExists(thanhToan.ThanhToanId))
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
            ViewData["DonHangId"] = new SelectList(_context.DonHangs, "DonHangId", "DonHangId", thanhToan.DonHangId);
            return View(thanhToan);
        }

        // GET: admins/ThanhToans/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thanhToan = await _context.ThanhToans
                .Include(t => t.DonHang)
                .FirstOrDefaultAsync(m => m.ThanhToanId == id);
            if (thanhToan == null)
            {
                return NotFound();
            }

            return View(thanhToan);
        }

        // POST: admins/ThanhToans/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var thanhToan = await _context.ThanhToans.FindAsync(id);
            if (thanhToan != null)
            {
                _context.ThanhToans.Remove(thanhToan);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ThanhToanExists(int id)
        {
            return _context.ThanhToans.Any(e => e.ThanhToanId == id);
        }
    }
}
