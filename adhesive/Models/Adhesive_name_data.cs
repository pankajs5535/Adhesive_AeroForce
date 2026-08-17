using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace adhesive.Models
{

    [Table("tbl_adhesive_name_data")]
    public class Adhesive_name_data
    {
        [Key]
        [Column("Id_and")]
        public int Id_and { get; set; }


        [Column("nomenclature")]
        public String Nomenclature { get; set; }

        [Column("rate")]
        public int Rate { get; set; }

        [Column("dates")]
        public DateTime MyDatetime { get; set; }

        //29-05-2021
        [Column("qty_mfg")]
        public int Qty_mfg { get; set; }


        [Column("cost")]
        public int Cost { get; set; }



        [Column("qty_storecredited")]
        public int Qty_storecredited { get; set; }


        //Try To Delete It

        /*[NotMapped]
        public List<SelectListItem> ListOfAdhesive { get; set; }
        */
    }
}
