using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using graduation_internship.Models;

namespace graduation_internship.Controllers
{
    public class HomeController : Controller
    {
        private readonly BookStoreOnlineContext _context;

        public HomeController(BookStoreOnlineContext context)
        {
            _context = context;
        }

        // Trang chủ USER
        public async Task<IActionResult> Index()
        {
            var sachMoi = await _context.Saches
                .Include(s => s.DanhMuc)
                .Include(s => s.NhaXuatBan)
                .OrderByDescending(s => s.SachId)
                .Take(12)
                .ToListAsync();

            return View(sachMoi);
        }

        // Trang sách theo danh mục
        public async Task<IActionResult> DanhMuc(int id)
        {
            var saches = await _context.Saches
                .Include(s => s.DanhMuc)
                .Where(s => s.DanhMucId == id)
                .ToListAsync();

            return View(saches);
        }

        // Chi tiết sách
        public async Task<IActionResult> ChiTiet(int id)
        {
            var sach = await _context.Saches
                .Include(s => s.DanhMuc)
                .Include(s => s.NhaXuatBan)
                .Include(s => s.TacGia)
                .FirstOrDefaultAsync(s => s.SachId == id);

            if (sach == null)
                return NotFound();

            return View(sach);
        }

        // Trang giới thiệu / quảng cáo cửa hàng
        public IActionResult Privacy()
        {
            // Nếu muốn gửi sách nổi bật: uncomment
            // var topSaches = _context.Saches.Take(6).ToList();
            // return View(topSaches);

            return View();  // tìm /Views/Home/Privacy.cshtml
        }
    }
}
