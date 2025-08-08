using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ks.Areas.Admin.Models;
using ks.Models;
using ks.Utilities;
namespace ks.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoginController : Controller
    {
        public readonly DataContext _dataContext;
        public LoginController(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(AdminUser user)
        {
            if (user == null)
            {
                return NotFound();
            }

            string pw = Functions.MD5Password(user.Password);
            var check = _dataContext.adminUsers.Where(m => (m.Email == user.Email) && (m.Password == pw)).FirstOrDefault();
            if (check == null)
            {
                Functions._MessageEmail = "Tên đăng nhập hoặc mật khẩu không hợp lệ";
                return View();
            }

            Functions._Message = string.Empty;
            Functions._UserID = check.UserID;
            Functions._UserName = string.IsNullOrEmpty(check.UserName) ? string.Empty : check.UserName;
            Functions._Email = string.IsNullOrEmpty(check.Email) ? string.Empty : check.Email;

            return RedirectToAction("Index", "Home");

        }

    }
}
