using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace adhesive.Models
{

    [Table("tbl_product_qty")]
    public class Product_qty
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("nomenclature")]
        public String Nomenclature { get; set; }

        [Column("rate_2020")]
        public int Rate { get; set; }

        [Column("qty_mfg")]
        public int Qty_mfg { get; set; }

        [Column("cost")]
        public int Cost { get; set; }

        [Column("qty_credidted")]
        public int Qty_credidted { get; set; }

        [Column("requirement")]
        public int Requirement { get; set; }


    }
}
