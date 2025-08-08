using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ks.Areas.Admin.Models
{
    [Table("User")]
    public class User
    {
        [Key]
        public int userid { get; set; }
        public string? username { get; set; }
        public string? password { get; set; }
        public string? email { get; set; }
        public bool? isactive { get; set; }
    }
}