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
    public class DichVuController : Controller
    {
        private readonly DataContext _context;
        public DichVuController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var mnList = _context.dichVus.OrderBy(m => m.DichVuID).ToList();
            return View(mnList);
        }
        // xóa 

        public IActionResult Delete(int? id) // một phương thức get asp mvc
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var mn = _context.dichVus.Find(id);
            if (mn == null)
            {
                return NotFound();
            }
            return View(mn);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var deleDichVu = _context.dichVus.Find(id);
            if (deleDichVu == null)
            {
                return NotFound();
            }
            _context.dichVus.Remove(deleDichVu);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        // hết 
        // tạo 
        public IActionResult Create()
        {
            var mnList = (from m in _context.Menus
                          select new SelectListItem()
                          {
                              Text = m.MenuName,
                              Value = m.MenuId.ToString(),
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

        public IActionResult Create(DichVu dichVu)
        {
            if (ModelState.IsValid)
            {
                _context.Add(dichVu);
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
            var mn = _context.dichVus.Find(id);
            if (mn == null)
            {
                return NotFound();
            }
            var mnList = (from m in _context.dichVus
                          select new SelectListItem()
                          {
                              Text = m.TenDichVu,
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

        public IActionResult Edit(DichVu mn)
        {
            if (ModelState.IsValid) // kiểm tra dữ liệu
            {

                _context.dichVus.Update(mn);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(mn);
        }
    }
}