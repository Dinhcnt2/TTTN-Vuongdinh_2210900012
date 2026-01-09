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
    public class DanhMucsController : Controller
    {
        private readonly BookStoreOnlineContext _context;

        public DanhMucsController(BookStoreOnlineContext context)
        {
            _context = context;
        }

        // GET: admins/DanhMucs
        public async Task<IActionResult> Index()
        {
            var bookStoreOnlineContext = _context.DanhMucs.Include(d => d.DanhMucCha);
            return View(await bookStoreOnlineContext.ToListAsync());
        }

        // GET: admins/DanhMucs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var danhMuc = await _context.DanhMucs
                .Include(d => d.DanhMucCha)
                .FirstOrDefaultAsync(m => m.DanhMucId == id);
            if (danhMuc == null)
            {
                return NotFound();
            }

            return View(danhMuc);
        }

        // GET: admins/DanhMucs/Create
        public IActionResult Create()
        {
            ViewData["DanhMucChaId"] = new SelectList(_context.DanhMucs, "DanhMucId", "DanhMucId");
            return View();
        }

        // POST: admins/DanhMucs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DanhMucId,TenDanhMuc,MoTa,DanhMucChaId")] DanhMuc danhMuc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(danhMuc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DanhMucChaId"] = new SelectList(_context.DanhMucs, "DanhMucId", "DanhMucId", danhMuc.DanhMucChaId);
            return View(danhMuc);
        }

        // GET: admins/DanhMucs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc == null)
            {
                return NotFound();
            }
            ViewData["DanhMucChaId"] = new SelectList(_context.DanhMucs, "DanhMucId", "DanhMucId", danhMuc.DanhMucChaId);
            return View(danhMuc);
        }

        // POST: admins/DanhMucs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DanhMucId,TenDanhMuc,MoTa,DanhMucChaId")] DanhMuc danhMuc)
        {
            if (id != danhMuc.DanhMucId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(danhMuc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DanhMucExists(danhMuc.DanhMucId))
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
            ViewData["DanhMucChaId"] = new SelectList(_context.DanhMucs, "DanhMucId", "DanhMucId", danhMuc.DanhMucChaId);
            return View(danhMuc);
        }

        // GET: admins/DanhMucs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var danhMuc = await _context.DanhMucs
                .Include(d => d.DanhMucCha)
                .FirstOrDefaultAsync(m => m.DanhMucId == id);
            if (danhMuc == null)
            {
                return NotFound();
            }

            return View(danhMuc);
        }

        // POST: admins/DanhMucs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc != null)
            {
                _context.DanhMucs.Remove(danhMuc);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DanhMucExists(int id)
        {
            return _context.DanhMucs.Any(e => e.DanhMucId == id);
        }
    }
}
