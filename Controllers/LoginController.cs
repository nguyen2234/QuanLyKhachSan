using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ks.Models;
using ks.Utilities;
using ks.Areas.Admin.Models;

namespace ks.Controllers
{

    public class LoginController : Controller
    {
        private readonly DataContext _dataContext;
        public LoginController(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(User user)
        {
            if (user == null)
            {
                return NotFound();
            }

            string pw = Functions.MD5Password(user.password);
            var check = _dataContext.users.Where(m => (m.email == user.email) && (m.password == pw)).FirstOrDefault();
            if (check == null)
            {
                Functions._message = "Email hoặc mật khẩu không đúng! ";
                return View();
            }

            Functions._message = string.Empty;
            Functions._userid = check.userid;
            Functions._username = string.IsNullOrEmpty(check.username) ? string.Empty : check.username;
            Functions._email = string.IsNullOrEmpty(check.email) ? string.Empty : check.email;

            return RedirectToAction("Index", "DichVu");

        }
    }
}
