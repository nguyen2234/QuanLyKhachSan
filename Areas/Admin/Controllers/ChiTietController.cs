using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ks.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ks.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ChiTietController : Controller
    {
        private readonly DataContext _context;
        public ChiTietController(DataContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var mnList = _context.chiTiets.OrderBy(m => m.DichVuID).ToList();
            return View(mnList);
        }


        // xoas
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var mn = _context.chiTiets.Find(id);
            if (mn == null)
            {
                return NotFound();
            }
            return View(mn);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var delCT = _context.chiTiets.Find(id);
            if (delCT == null)
            {
                return NotFound();
            }
            _context.chiTiets.Remove(delCT);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        // hết 
        // tạo 

        public IActionResult Create()
        {
            var mnList = (from m in _context.chiTiets
                          select new SelectListItem()
                          {
                              Text = m.MieuTa,
                              Value = m.DichVuID.ToString(),
                          }).ToList();
            mnList.Insert(0, new SelectListItem()
            {
                Text = "---Select---",
                Value = string.Empty
            });
            ViewBag.mnList = mnList;
            return View();
        }
        [HttpPost]
        public IActionResult Create(ChiTiet chiTiet)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chiTiet);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        // hết phần tạo
        // sửa

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var mn = _context.chiTiets.Find(id);
            if (mn == null)
            {
                return NotFound();
            }
            var mnList = (from m in _context.chiTiets
                          select new SelectListItem()
                          {
                              Text = m.SoPhong,
                              Value = m.DichVuID.ToString(),
                          }).ToList();
            mnList.Insert(0, new SelectListItem()
            {
                Text = "---Select---",
                Value = string.Empty
            });
            ViewBag.mnList = mnList;
            return View(mn);
        }
        [HttpPost]
        public IActionResult Edit(ChiTiet mn)
        {
            if (ModelState.IsValid)
            {
                _context.chiTiets.Update(mn);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(mn);
        }
    }
}