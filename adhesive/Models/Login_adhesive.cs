using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace adhesive.Models
{
    [Table("tbl_login_adhesive")]
    public class Login_adhesive
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("username")]
        public String Username { get; set; }

        [Column("password")]
        public String Password { get; set; }

    }
}
