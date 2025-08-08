using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ks.Models;
using ks.Utilities;

namespace ks.Controllers;

public class HomeController : Controller
{
    private readonly DataContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger, DataContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult LogOut()
    {
        Functions._userid = 0;
        Functions._username = string.Empty;
        Functions._email = string.Empty;
        Functions._messageemail = string.Empty;
        Functions._message = string.Empty;
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
