using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class PODetailsTr : BaseModel
    {
        [Key]
        public int Id { get; set; }
        public string Order_Number { get; set; }
        public int? Line_Number { get; set; }
        public string Sequence { get; set; }
        public string Item { get; set; }
        public string Description { get; set; }
        public string Ordered_Quantity { get; set; }
        public string Pending_Quantity { get; set; }
        public string Unit { get; set; }
        public string Purchase_Price { get; set; }
        public string Currency { get; set; }
        public string Size { get; set; }
        [DataType(DataType.Date)]
        public DateTime? Order_Date { get; set; }
        [DataType(DataType.Date)]
        public DateTime? Planned_RC_DateHeader { get; set; }
        [DataType(DataType.Date)]
        public DateTime? Planned_RC_DateLine { get; set; }
        public string Warehouse { get; set; }
        public string Buyer { get; set; }
        public string GMM_Drw_Numbr { get; set; }
        public string Drawing_Number { get; set; }
        public string Revision_Number { get; set; }
        public string Supplier_ID { get; set; }
        public string Sales_Order { get; set; }
        public string BP_Code { get; set; }
        public int TrType { get; set; }
        
    }
}
