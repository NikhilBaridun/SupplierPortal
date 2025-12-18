using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class TransactionMaster  
    {
        [Key]
        public int ID { get; set; }
        public int UID { get; set; }
        public int QLTInspID { get; set; }
        public string ActionTaken { get; set; }
        public DateTime? CreatedAt { get; set; }

    }
}
