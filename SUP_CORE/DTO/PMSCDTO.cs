using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.DTO
{
    public class PMSCDTO
    {
        public int Id { get; set; }
        public string Purchase_Order { get; set; }
        public string PO_line { get; set; }
        public string PO_Sequence { get; set; }
        public string Parent_Item_Code { get; set; }
        public string Parent_Item_Description { get; set; }
        [DataType(DataType.Date)]
        public DateTime? PO_Date { get; set; }
        public string Unit_Price { get; set; }
        public string Total_Amount { get; set; }
        public string Order_Qty { get; set; }
        public string Received_Qty { get; set; }
        public string Pending_Qty_of_Parent_Item { get; set; }
        [DataType(DataType.Date)]
        public DateTime? Planned_receipt_date { get; set; }
        public string Material_Sequence { get; set; }
        public string Child_Item_Code { get; set; }
        public string Child_Item_Description { get; set; }
        public string Required_Qty { get; set; }
        public string Unit { get; set; }
        public string Line_Satus { get; set; }
        public string Qty_Pending_to_be_Shipped { get; set; }
        public string Stock_of_Child_Item { get; set; }
        public string Planned_Receipt_Date_of_Child_Item { get; set; }
        public string Supply_to_Warehouse { get; set; }
        public string Supply_to_Warehouse_Description { get; set; }
        public string Transfer_Type { get; set; }
        public string Order_Origin { get; set; }
        public string Supply_Order_No { get; set; }
        public string Supply_Order_Line { get; set; }
        [DataType(DataType.Date)]
        public DateTime? TRF_Date { get; set; }
        public string Subcontrator { get; set; }
        public string Subcontractor_Name { get; set; }
        public string Subcontractor_Location { get; set; }
        public string DC_Number { get; set; }
        public string Shipment { get; set; }
        public string Shipment_line { get; set; }
        public string Delivered_Quantity { get; set; }
        public string Pending_Quantity_at_Subcontractor_site { get; set; }
        [DataType(DataType.Date)]
        public DateTime? DC_Date { get; set; }
        public int? Number_of_days { get; set; }
        public string Ship_From_Warehouse { get; set; }
        public string Ship_From_warehouse_description { get; set; }
        public int TotalRows { get; set; }
        public int? Total { get; set; }
        public string GMM_Drw_Numbr { get; set; }
        public string BP_Code { get; set; }
        public string BP_Name { get; set; }
        public string Buyer_Name { get; set; }
        public string Office { get; set; }
        public string Drawing { get; set; }
        public string Rev { get; set; }
    }
}
