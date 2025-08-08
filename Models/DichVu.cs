using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ks.Models
{
    [Table("DichVu")]
    public class DichVu
    {
        [Key]
        public int DichVuID { get; set; }
        public string? TenDichVu { get; set; }
        public string? Gia { get; set; }
        public string? Mieuta { get; set; }
        public string? Img { get; set; }
        public bool? IsActive { get; set; }

    }
}