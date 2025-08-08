using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ks.Models
{
    [Table("ThongKe")]
    public class ThongKe
    {
        [Key]
        public int BookId { get; set; }
        public string? Name { get; set; }
        public string? TenDichVu { get; set; }
        public string? Email { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string? Phone { get; set; }
        public int userid { get; set; }
        public string? Note { get; set; }
        public string? username { get; set; }
    }
}