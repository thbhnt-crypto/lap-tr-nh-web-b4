using LapTrinhWebB4.Models;
using Microsoft.AspNetCore.Mvc;

namespace LapTrinhWebB4.Controllers;

public class RegisterController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(User user)
    {
        if (ModelState.IsValid)
        {
            ViewBag.Message = "Đăng ký thành công!";
            ModelState.Clear();
            return View(new User());
        }

        return View(user);
    }
}
