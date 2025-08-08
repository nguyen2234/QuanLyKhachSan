using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ks.Areas.Admin.Models;
using ks.Controllers;
using ks.Models;
using ks.Utilities;
namespace ks.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RegisterController : Controller
    {
        private readonly DataContext _context;
        public RegisterController(DataContext context)
        {
            _context = context;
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
            var check = _context.adminUsers.Where(m => (m.UserName == user.UserName)).FirstOrDefault();
            if (check != null)
            {
                Functions._MessageEmail = "Trùng lặp Email";
                return RedirectToAction("Index", "Register");
            }

            Functions._MessageEmail = string.Empty;
            user.Password = Functions.MD5Password(user.Password);

            _context.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Index", "Login");


        }
    }
}
