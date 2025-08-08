using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ks.Controllers;
using ks.Utilities;
using ks.Areas.Admin.Models;
using ks.Models;

namespace ks.Controllers
{
    public class RegisterController : Controller
    {
        private readonly DataContext _dataContext;
        public RegisterController(DataContext dataContext)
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
            var check = _dataContext.users.Where(m => m.email == user.email).FirstOrDefault();
            if (check != null)
            {
                Functions._messageemail = "Sai Email";
                return RedirectToAction("Index", "Register");
            }

            Functions._messageemail = string.Empty;
            user.password = Functions.MD5Password(user.password);
            int usid = 0;
            try
            {
                usid = (from p in _dataContext.users
                        orderby p.userid descending
                        select p.userid).Take(1).ToList()[0];
            }
            catch { usid = 0; };
            user.userid = usid + 1;
            _dataContext.Add(user);
            _dataContext.SaveChanges();
            return RedirectToAction("Index", "Login");


        }
    }
}
