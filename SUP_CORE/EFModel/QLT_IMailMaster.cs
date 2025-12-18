using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class QLT_IMailMaster
    {
        [Key]
        public int id { get; set; }
        public string CTNumbr { get; set; }
        public string BuyerMail { get; set; }
        public string SupplierMail { get; set; }
        public string QCMGRMail { get; set; }
        public string QCEngMail { get; set; }
        public string PO { get; set; } 

    }
}
