using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModelViews
{
    public class RejectList
    {
        public int? SumOfRejInspCall {  get; set; } 
        public decimal? SumOfRejQty { get; set; }
        public string RejReason { get; set; }
    }
}
