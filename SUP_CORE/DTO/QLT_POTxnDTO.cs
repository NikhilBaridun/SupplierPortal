using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.DTO
{
    public class QLT_POTxnDTO
    { 
        public int TrID { get; set; }
        public string UserName { get; set; }
        public string Role { get; set; }
        public int CTNumbr { get; set; }
        public string ActionTaken { get; set; } 
        public DateTime? CreatedAt { get; set; } 
        public decimal AQTY { get; set; }
        public decimal RQTY { get; set; }
        public decimal RWQTY { get; set; }  
        public string RReason { get; set; }
    }
}
