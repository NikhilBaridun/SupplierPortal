using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class SupRelTrs
    {
        [Key]
        public int Id { get; set; }
        public string Order_Number { get; set; }
        public int? Line_Number { get; set; }
        public string Item { get; set; }
        public string Desc { get; set; }
        public string Drawing_Number { get; set; }
        public string Revision_Number { get; set; }
        public string Supp_Remarks { get; set; }
        public decimal? Qty_Offered { get; set; }
    }
}
