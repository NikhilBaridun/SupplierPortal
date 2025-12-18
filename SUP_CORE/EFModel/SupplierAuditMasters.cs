using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class SupplierAuditMasters
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Select Supplier Name")]
        public string SupplierName { get; set; }
          [Required(ErrorMessage = "Enter Product Category")]
        public string ProdCatName { get; set; }
        public DateTime? AssessmentDate { get; set; }
        [Required(ErrorMessage = "Enter Contact Person")]
        public string ContactPerson { get; set; }
        [Required(ErrorMessage = "Enter Email")]
        //[RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format")]
        public string Email { get; set; }
         [Required(ErrorMessage = "Enter Supplier Address")]
        public string SupplierAddress { get; set; }
          [Required(ErrorMessage = "Enter Phone Number")]
          [RegularExpression(@"^\d{10}$", ErrorMessage = "Please Enter 10 digits Phone Number.")]
        public string MobileNo { get; set; }
        [Required(ErrorMessage = "Select Purchaser")]
        public string Purchaser { get; set; }
          [Required(ErrorMessage = "Enter Audities Name")]
        public string AuditiesName { get; set; }
        [Required(ErrorMessage = "Enter Auditor Name")]
        public string AuditorName { get; set; }
         [Required(ErrorMessage = "Enter Document Number")]
        public string DocumentNo { get; set; }
          [Required(ErrorMessage = "Enter Revision Number")]
        public string RevisionNo { get; set; }
        public DateTime? SDate { get; set; }
        public int Status { get; set; }
        public int MaxScore { get; set; }
        public int AchievedScore { get; set; }
        public string SupplierComment { get; set; }
        public string AuditorComment { get; set; }
        public bool? IsDelete { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsEnggMngReq { get; set; }
        public bool IsQltyMngReq { get; set; }
        public string ConclusionRemark { get; set; }
        public string ClauseTotalPercentage { get; set; }
        public string RClauseTotalPercentage { get; set; }
        public int? RevisedScore { get; set; }
        public DateTime? LastReviewDate { get; set; }
        public string Grade { get; set; }
        public string RGrade { get; set; }
    }
}
