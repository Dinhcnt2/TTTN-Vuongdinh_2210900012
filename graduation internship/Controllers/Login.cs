using Microsoft.AspNetCore.Mvc;

namespace graduation_internship.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string username, string password)
        {
            // ví dụ kiểm tra tạm
            if (username == "admin" && password == "123")
            {
                TempData["Message"] = "Đăng nhập thành công!";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
            return View();
        }
    }
}
