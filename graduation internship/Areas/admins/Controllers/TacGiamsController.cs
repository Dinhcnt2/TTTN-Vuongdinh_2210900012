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
    public class TacGiamsController : Controller
    {
        private readonly BookStoreOnlineContext _context;

        public TacGiamsController(BookStoreOnlineContext context)
        {
            _context = context;
        }

        // GET: admins/TacGiams
        public async Task<IActionResult> Index()
        {
            return View(await _context.TacGia.ToListAsync());
        }

        // GET: admins/TacGiams/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tacGium = await _context.TacGia
                .FirstOrDefaultAsync(m => m.TacGiaId == id);
            if (tacGium == null)
            {
                return NotFound();
            }

            return View(tacGium);
        }

        // GET: admins/TacGiams/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: admins/TacGiams/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TacGiaId,TenTacGia,TieuSu")] TacGium tacGium)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tacGium);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tacGium);
        }

        // GET: admins/TacGiams/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tacGium = await _context.TacGia.FindAsync(id);
            if (tacGium == null)
            {
                return NotFound();
            }
            return View(tacGium);
        }

        // POST: admins/TacGiams/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TacGiaId,TenTacGia,TieuSu")] TacGium tacGium)
        {
            if (id != tacGium.TacGiaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tacGium);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TacGiumExists(tacGium.TacGiaId))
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
            return View(tacGium);
        }

        // GET: admins/TacGiams/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tacGium = await _context.TacGia
                .FirstOrDefaultAsync(m => m.TacGiaId == id);
            if (tacGium == null)
            {
                return NotFound();
            }

            return View(tacGium);
        }

        // POST: admins/TacGiams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tacGium = await _context.TacGia.FindAsync(id);
            if (tacGium != null)
            {
                _context.TacGia.Remove(tacGium);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TacGiumExists(int id)
        {
            return _context.TacGia.Any(e => e.TacGiaId == id);
        }
    }
}
