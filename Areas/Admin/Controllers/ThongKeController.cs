using System.Reflection;
using System.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ks.Models;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;

namespace ks.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ThongKeController : Controller
    {
        private readonly DataContext _context;
        public ThongKeController(DataContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var list = _context.thongKes.OrderBy(m => m.BookId).ToList();
            return View(list);
        }


        public IActionResult ExportExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Lấy danh sách dữ liệu từ cơ sở dữ liệu
            var data = _context.thongKes.OrderBy(m => m.BookId).ToList();

            using (var package = new ExcelPackage())
            {
                // Tạo sheet mới
                var worksheet = package.Workbook.Worksheets.Add("ThongKe");

                // Tạo header
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "Tên tài khoản";
                worksheet.Cells[1, 3].Value = "Tên khách hàng";
                worksheet.Cells[1, 4].Value = "Tên dịch vụ";
                worksheet.Cells[1, 5].Value = "Số điện thoại";
                worksheet.Cells[1, 6].Value = "Email";
                worksheet.Cells[1, 7].Value = "Ngày đặt phòng";
                worksheet.Cells[1, 8].Value = "Ngày trả phòng";



                // Ghi dữ liệu
                int row = 2;
                foreach (var item in data)
                {
                    worksheet.Cells[row, 1].Value = item.userid;
                    worksheet.Cells[row, 2].Value = item.username;
                    worksheet.Cells[row, 3].Value = item.Name;
                    worksheet.Cells[row, 4].Value = item.TenDichVu;
                    worksheet.Cells[row, 5].Value = item.Phone;
                    worksheet.Cells[row, 6].Value = item.Email;
                    worksheet.Cells[row, 7].Value = item.StartDateTime.ToString("dd/MM/yyyy HH:mm");
                    worksheet.Cells[row, 8].Value = item.EndDateTime.ToString("dd/MM/yyyy HH:mm");


                    row++;
                }

                // Định dạng sheet
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Trả file Excel
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;
                string fileName = "ThongKe.xlsx";
                string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                return File(stream, contentType, fileName);
            }
        }


    }
}