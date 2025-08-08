using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ks.Models;
using Microsoft.AspNetCore.Mvc;
using ks.Utilities;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace ks.Controllers;

public class DichVuController : Controller
{
    private readonly ILogger<DichVuController> _logger;
    private readonly DataContext _context;
    public DichVuController(ILogger<DichVuController> logger, DataContext context)
    {
        _logger = logger;
        _context = context;
    }
    public IActionResult Index()
    {
        var dv = _context.dichVus.Where(m => m.IsActive == true).ToList();
        return View(dv);
    }
    [Route("/DichVu/ChiTiet/{id:int}")]
    public IActionResult ChiTiet(int? id)
    {
        if (!Functions.IsLogin1())
            return RedirectToAction("Index", "Login");
        var ct = _context.chiTiets.FirstOrDefault(m => m.DichVuID == id);

        return View(ct);
    }


}
