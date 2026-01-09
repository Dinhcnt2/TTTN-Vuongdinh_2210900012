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
    public class SachesController : Controller
    {
        private readonly BookStoreOnlineContext _context;

        public SachesController(BookStoreOnlineContext context)
        {
            _context = context;
        }

        // GET: admins/Saches
        public async Task<IActionResult> Index()
        {
            var bookStoreOnlineContext = _context.Saches.Include(s => s.DanhMuc).Include(s => s.NhaXuatBan);
            return View(await bookStoreOnlineContext.ToListAsync());
        }

        // GET: admins/Saches/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sach = await _context.Saches
                .Include(s => s.DanhMuc)
                .Include(s => s.NhaXuatBan)
                .FirstOrDefaultAsync(m => m.SachId == id);
            if (sach == null)
            {
                return NotFound();
            }

            return View(sach);
        }

        // GET: admins/Saches/Create
        public IActionResult Create()
        {
            ViewData["DanhMucId"] = new SelectList(_context.DanhMucs, "DanhMucId", "DanhMucId");
            ViewData["NhaXuatBanId"] = new SelectList(_context.NhaXuatBans, "NhaXuatBanId", "NhaXuatBanId");
            return View();
        }

        // POST: admins/Saches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SachId,TenSach,GiaBan,GiaNhap,MoTa,NamXuatBan,SoTrang,Isbn,DanhMucId,NhaXuatBanId")] Sach sach)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sach);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DanhMucId"] = new SelectList(_context.DanhMucs, "DanhMucId", "DanhMucId", sach.DanhMucId);
            ViewData["NhaXuatBanId"] = new SelectList(_context.NhaXuatBans, "NhaXuatBanId", "NhaXuatBanId", sach.NhaXuatBanId);
            return View(sach);
        }

        // GET: admins/Saches/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sach = await _context.Saches.FindAsync(id);
            if (sach == null)
            {
                return NotFound();
            }
            ViewData["DanhMucId"] = new SelectList(_context.DanhMucs, "DanhMucId", "DanhMucId", sach.DanhMucId);
            ViewData["NhaXuatBanId"] = new SelectList(_context.NhaXuatBans, "NhaXuatBanId", "NhaXuatBanId", sach.NhaXuatBanId);
            return View(sach);
        }

        // POST: admins/Saches/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SachId,TenSach,GiaBan,GiaNhap,MoTa,NamXuatBan,SoTrang,Isbn,DanhMucId,NhaXuatBanId")] Sach sach)
        {
            if (id != sach.SachId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sach);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SachExists(sach.SachId))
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
            ViewData["DanhMucId"] = new SelectList(_context.DanhMucs, "DanhMucId", "DanhMucId", sach.DanhMucId);
            ViewData["NhaXuatBanId"] = new SelectList(_context.NhaXuatBans, "NhaXuatBanId", "NhaXuatBanId", sach.NhaXuatBanId);
            return View(sach);
        }

        // GET: admins/Saches/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sach = await _context.Saches
                .Include(s => s.DanhMuc)
                .Include(s => s.NhaXuatBan)
                .FirstOrDefaultAsync(m => m.SachId == id);
            if (sach == null)
            {
                return NotFound();
            }

            return View(sach);
        }

        // POST: admins/Saches/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sach = await _context.Saches.FindAsync(id);
            if (sach != null)
            {
                _context.Saches.Remove(sach);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SachExists(int id)
        {
            return _context.Saches.Any(e => e.SachId == id);
        }
    }
}
