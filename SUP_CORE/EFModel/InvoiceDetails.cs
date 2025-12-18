using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class InvoiceDetails : BaseModel
    {
        [Key]
        public int Id { get; set; }
        public string BPCode { get; set; }
        public string BPName { get; set; }
        public string OrderNo { get; set; }
        public int? Line { get; set; }
        public string InvoiceNo { get; set; }
        [DataType(DataType.Date)]
        public DateTime? InvoiceDate { get; set; }
        public string AmtInvoiceCurrency { get; set; }
        public string AmtHomeCurrency { get; set; }
        public string TrType { get; set; }
        public string GMMDocRefNo { get; set; }
    }
}
