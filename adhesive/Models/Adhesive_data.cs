using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace adhesive.Models
{
    [Table("tbl_adhesive_data")]
    public class Adhesive_data
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("nomenclature")]
        public String Nomenclature { get; set; }

        [Column("batch_no")]
        public String Batch_no { get; set; }

        [Column("qty_mfg")]
        public int Qty_mfg { get; set; }

        [Column("mfg_on")]
        //public String Mfg_on { get; set; }
        public DateTime Mfg_on { get; set; }

        [Column("storecredited_on")]
        //public String Storecredited_on { get; set; }
        public DateTime Storecredited_on { get; set; }


        //public string Result { get; set; }


    }
}
