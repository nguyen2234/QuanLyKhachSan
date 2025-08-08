using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ks.Models
{
    [Table("ChiTiet")]
    public class ChiTiet
    {
        [Key]
        public int DichVuID { get; set; }
        public string? DienTich { get; set; }
        public int SoGiuong { get; set; }
        public string? SoPhong { get; set; }
        public bool? IsActive { get; set; }
        public int Status { get; set; }
        public string? MieuTa { get; set; }
        public string? BaiViet { get; set; }
        public string? ImgCT1 { get; set; }
        public int PhongTam { get; set; }
        public int DieuHoa { get; set; }

    }
}