using Microsoft.AspNetCore.Mvc;

namespace graduation_internship.Controllers
{
    public class RegisterController : Controller
    {
        // GET: /Register
        public IActionResult Index()
        {
            return View(); // tìm /Views/Register/Index.cshtml
        }

        // POST: /Register
        [HttpPost]
        public IActionResult Index(string username, string password, string confirmPassword)
        {
            // Kiểm tra mật khẩu và xác nhận
            if (password != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu và xác nhận mật khẩu không khớp!";
                return View();
            }

            // TODO: Lưu thông tin user vào cơ sở dữ liệu ở đây
            // Ví dụ tạm thời:
            TempData["Message"] = "Đăng ký thành công! Bạn có thể đăng nhập ngay.";
            return RedirectToAction("Index", "Login");
        }
    }
}
