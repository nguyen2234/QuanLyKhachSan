using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ks.Components;
using Microsoft.EntityFrameworkCore;
using ks.Areas.Admin.Models;

namespace ks.Models
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Menu> Menus { get; set; }
        public DbSet<AdminMenu> AdminMenus { get; set; }
        public DbSet<DichVu> dichVus { get; set; }
        public DbSet<ChiTiet> chiTiets { get; set; }
        public DbSet<AdminUser> adminUsers { get; set; }
        public DbSet<User> users { get; set; }
        public DbSet<Book> books { get; set; }
        public DbSet<ThongKe> thongKes { get; set; }
        public DbSet<Rate> rates { get; set; }
    }
}