using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace adhesive.Models
{
    [Table("tbl_admin")]
    public class Admin
    {
        [Column("admin_id")]
        public int Id { get; set; }

        [Column("admin_fname")]
        public String Fname { get; set; }

        [Column("admin_lname")]
        public String Lname { get; set; }

        [Column("admin_password")]
        public String Password { get; set; }

        [Column("admin_gender")]
        public String Gender { get; set; }

        [Column("admin_email")]
        public String Email { get; set; }

        [Column("admin_phone")]
        public int Phone { get; set; }

        [Column("admin_question")]
        public String Question { get; set; }

        [Column("admin_answer")]
        public String Answer { get; set; }


    }
}
