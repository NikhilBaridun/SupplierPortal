using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SUP_CORE.EFModel
{
    public class VendorMaster : BaseModel
    {
        public VendorMaster()
        {
            this.SuppDocRel = new List<SuppDocRel>();
            this.SupRelMDTrs = new List<SupRelMDTrs>();
        }
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Required")]
        public DateTime? ESTdate { get; set; }
        [Required(ErrorMessage = "Required")]
        public string NameContact { get; set; }
        [Required(ErrorMessage = "Required")]
        public string Address { get; set; }
        [Required(ErrorMessage = "Required")]
        public string City { get; set; }
        [ForeignKey("CountryMasters")]
        [Required(ErrorMessage = "Required")]
        public int? CountryMaster_Id { get; set; }
        public CountryMaster CountryMasters { get; set; }
        [ForeignKey("StateMasters")]
        [Required(ErrorMessage = "Required")]
        public int? StateMaster_Id { get; set; }
        public StateMaster StateMasters { get; set; }
        public string StateName { get; set; }
        public string BEmail { get; set; }
        public int? SID { get; set; }
        public string Status { get; set; }
        public string BRemarks { get; set; }

        //[Required(ErrorMessage = "Required")]
        //[RegularExpression(@"^\d{6}(-\d{4})?$", ErrorMessage = "Not a Valid Pin Code.")]
        public string PinCode { get; set; }
        //[Required(ErrorMessage = "Required")]
        //[DataType(DataType.PhoneNumber)]
        //[RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Not a valid phone number")]
        public string MobileNo { get; set; }
        public string OfficeNo { get; set; }
        public string MobileNo2 { get; set; }
        //[Required(ErrorMessage = "Required")]
        //[EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string EmailId { get; set; }
        public string EmailId1 { get; set; }
        //[Required(ErrorMessage = "Required")]
        //[StringLength(10, MinimumLength = 10)]
        //[RegularExpression("^([A-Za-z]){5}([0-9]){4}([A-Za-z]){1}$", ErrorMessage = "Invalid PAN Number")]
        public string PAN { get; set; }
        //[StringLength(15, MinimumLength = 15)]
        //[Required(ErrorMessage = "Required")]
        //[RegularExpression(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$", ErrorMessage = "Invalid GST Number.")]
        public string GST { get; set; }
        public bool? TypeFirmCB1 { get; set; }
        public bool? TypeFirmCB2 { get; set; }
        public bool? TypeFirmCB3 { get; set; }
        public bool? TypeFirmCB4 { get; set; }
        public bool? TypeFirmCB5 { get; set; }
        public bool? TypeBusCB1 { get; set; }
        public bool? TypeBusCB2 { get; set; }
        public bool? TypeBusCB3 { get; set; }
        public bool? TypeBusCB4 { get; set; }
        public bool? TypeBusCB5 { get; set; }
        public bool? TypeBusCB6 { get; set; }

        [Required(ErrorMessage = "Required")]
        public string NameMD { get; set; }

        [Required(ErrorMessage = "Required")]
        public string ContactNoMD { get; set; }

        [Required(ErrorMessage = "Required")]
        public string EMailIDMD { get; set; }

        [Required(ErrorMessage = "Required")]
        public string NameQT { get; set; }

        [Required(ErrorMessage = "Required")]
        public string ContactNoQT { get; set; }

        [Required(ErrorMessage = "Required")]
        public string EMailIDQT { get; set; }

        public string Year1 { get; set; }
        public string Year2 { get; set; }
        public string Year3 { get; set; }
        [ForeignKey("CurrencyMasters")]
        [Required(ErrorMessage = "Required")]
        public int? CRMaster_Id { get; set; }
        public CurrencyMaster CurrencyMasters { get; set; }

        public bool? MsMECBMI1 { get; set; }
        public bool? MsMECBMI2 { get; set; }
        public string CustName1 { get; set; }
        public string TypeOfInd1 { get; set; }
        public string BSinY1 { get; set; }
        public string BFY1 { get; set; }
        public string CustDet1 { get; set; }
        public string CustName2 { get; set; }
        public string TypeOfInd2 { get; set; }
        public string BSinY2 { get; set; }
        public string BFY2 { get; set; }
        public string CustDet2 { get; set; }
        public string CustName3 { get; set; }
        public string TypeOfInd3 { get; set; }
        public string BSinY3 { get; set; }
        public string BFY3 { get; set; }
        public string CustDet3 { get; set; }
        public string CustName4 { get; set; }
        public string TypeOfInd4 { get; set; }
        public string BSinY4 { get; set; }
        public string BFY4 { get; set; }
        public string CustDet4 { get; set; }
        public string CustName5 { get; set; }
        public string TypeOfInd5 { get; set; }
        public string BSinY5 { get; set; }
        public string BFY5 { get; set; }
        public string CustDet5 { get; set; }

        //ERP 1
        public string ERPAdd1 { get; set; }
        public string ERPCity1 { get; set; }
        public string ERPState1 { get; set; }
        public string ERPCountry1 { get; set; }
        public string ERPPinCode1 { get; set; }
        public string ERPPhoneNo1 { get; set; }
        public string ERPFaxNo1 { get; set; }
        public string ERPMobNo1 { get; set; }
        public string ERPEmailId1 { get; set; }
        public string ERPGST1 { get; set; }

        //ERP 2
        public string ERPAdd2 { get; set; }
        public string ERPCity2 { get; set; }
        public string ERPState2 { get; set; }
        public string ERPCountry2 { get; set; }
        public string ERPPinCode2 { get; set; }
        public string ERPPhoneNo2 { get; set; }
        public string ERPFaxNo2 { get; set; }
        public string ERPMobNo2 { get; set; }
        public string ERPEmailId2 { get; set; }
        public string ERPGST2 { get; set; }

        //ERP 3
        public string ERPAdd3 { get; set; }
        public string ERPCity3 { get; set; }
        public string ERPState3 { get; set; }
        public string ERPCountry3 { get; set; }
        public string ERPPinCode3 { get; set; }
        public string ERPPhoneNo3 { get; set; }
        public string ERPFaxNo3 { get; set; }
        public string ERPMobNo3 { get; set; }
        public string ERPEmailId3 { get; set; }
        public string ERPGST3 { get; set; }
        public int? NoEmp { get; set; }
        public string Othrs { get; set; }
        public string Sales { get; set; }
        public string Engineering { get; set; }
        public string Production { get; set; }
        public string QAQC { get; set; }
        public virtual List<SuppDocRel> SuppDocRel { get; set; }
        public virtual List<SupRelMDTrs> SupRelMDTrs { get; set; }

    }
    public class SuppDocRel
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("VendorMaster")]
        public int VendorMaster_Id { get; set; }
        public VendorMaster VendorMaster { get; set; }

        public string Doc { get; set; }
        public string DocPath { get; set; }
        [NotMapped]
        public string Doc1 { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileUpload1 { get; set; }
        [NotMapped]
        public string DocPath1 { get; set; }
        [NotMapped]
        public string Doc2 { get; set; }
        [NotMapped]
        public string DocPath2 { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileUpload2 { get; set; }
        [NotMapped]
        public string Doc3 { get; set; }
        [NotMapped]
        public string DocPath3 { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileUpload3 { get; set; }
        [NotMapped]
        public string Doc4 { get; set; }
        [NotMapped]
        public string DocPath4 { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileUpload4 { get; set; }
        [NotMapped]
        public string Doc5 { get; set; }
        [NotMapped]
        public string DocPath5 { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileUpload5 { get; set; }
        [NotMapped]
        public string Doc6 { get; set; }
        [NotMapped]
        public string DocPath6 { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileUpload6 { get; set; }
        [NotMapped]
        public string Doc7 { get; set; }
        [NotMapped]
        public string DocPath7 { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileUpload7 { get; set; }


        [NotMapped]
        public string Doc8 { get; set; }
        [NotMapped]
        public string DocPath8 { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileUpload8 { get; set; }

        [NotMapped]
        public string Doc9 { get; set; }
        [NotMapped]
        public string DocPath9 { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileUpload9 { get; set; }
        [NotMapped]
        public string Doc10 { get; set; }
        [NotMapped]
        public string DocPath10 { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileUpload10 { get; set; }
        [NotMapped]
        public string Doc11 { get; set; }
        [NotMapped]
        public string DocPath11 { get; set; }
        [NotMapped]
        public HttpPostedFileBase FileUpload11 { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public string Doc14 { get; set; }
        [NotMapped]
        public string DocPath14 { get; set; }
        [NotMapped]
        public HttpPostedFileBase MSMEDoc { get; set; }

        [NotMapped]
        public string DrpDoc { get; set; }
        
    }
    public class SupRelMDTrs
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("VendorMaster")]
        public int VendorMaster_Id { get; set; }
        public VendorMaster VendorMaster { get; set; }

        public string CodeList { get; set; }
        public string PDI { get; set; }
        public string Size { get; set; }
        public string Grade { get; set; }
        public bool IsDelete { get; set; }
    }
}
