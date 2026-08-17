using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace adhesive.Models
{

    [Table("tbl_user")]
    public class User
    {
        [Column("user_id")]
        public int Id { get; set; }

        [Column("user_fname")]
        public String Fname { get; set; }

        [Column("user_lname")]
        public String Lname { get; set; }

        [Column("user_password")]
        public String Password { get; set; }

        [Column("user_gender")]
        public String Gender { get; set; }

        [Column("user_email")]
        public String Email { get; set; }

        [Column("user_phone")]
        public int Phone { get; set; }

        [Column("usr_question")]
        public String Question { get; set; }

        [Column("user_answer")]
        public String Answer { get; set; }



    }
}
