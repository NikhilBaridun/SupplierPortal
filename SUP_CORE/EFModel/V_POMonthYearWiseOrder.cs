using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class V_POMonthYearWiseOrder
    {
        [Key]
        public string WareHouse { get; set; }
        public int TotalCount { get; set; }
    }
}
