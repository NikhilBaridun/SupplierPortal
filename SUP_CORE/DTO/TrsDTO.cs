using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.DTO
{
    public class TrsDTO
    {
        public int Id { get; set; }
        public string Order_Number { get; set; }
        public string CTNumbr { get; set; }
        public int Line_Number { get; set; }
        public string ActionTaken { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string UserName { get; set; }
        public string Role { get; set; }
        public string RCode { get; set; }
        public string RReason { get; set; }
        public string Item { get; set; }
        public string BP_Name { get; set; }
        public string Warehouse { get; set; }
        public string Buyer { get; set; }
    }
}
