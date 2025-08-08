using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ks.Models
{
    [Table("DanhGia")]
    public class Rate
    {
        [Key]
        public int IDName { get; set; }
        public string? Comments { get; set; }
        public string? Name { get; set; }
        public string? Job { get; set; }
        public bool? IsActive { get; set; }
        public string? Img { get; set; }
    }
}