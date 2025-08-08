using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ks.Models;
using Microsoft.AspNetCore.Mvc;

namespace ks.Controllers;

public class LienHeController : Controller
{
    private readonly DataContext _context;
    private readonly ILogger<LienHeController> _logger;
    public LienHeController(ILogger<LienHeController> logger, DataContext context)
    {
        _logger = logger;
        _context = context;
    }
    public IActionResult Index()
    {
        return View();
    }
}
