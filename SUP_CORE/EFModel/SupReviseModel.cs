using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class SupReviseModel
    {
        [Key]
        public int Id { get; set; }
        public int? SupMasterId { get; set; }
        public string SupplierName { get; set; }
        public string ProdCatName { get; set; }
        public string AssessmentDate { get; set; }
        public string ContactPerson { get; set; }
        public string Email { get; set; }
        public string SupplierAddress { get; set; }
        public string MobileNo { get; set; }
        public string Purchaser { get; set; }
        public string AuditiesName { get; set; }
        public string AuditorName { get; set; }
        public string DocumentNo { get; set; }
        public string RevisionNo { get; set; }
        public string SDate { get; set; }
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
        public double FinalPercentage { get; set; }
        public string EnggManager { get; set; }
        public string QualityManager { get; set; }
        public double TotalMaxScore { get; set; }
        public double TotalReviseScore { get; set; }
        public string RGrade { get; set; }
        public List<SupTransition> TransitionList { get; set; }
    }
    public class SupTransition
    {
        public int Id { get; set; }
        public int SerialNumber { get; set; }
        public int SupMasterId { get; set; }
        public int ClauseId { get; set; }
        public string Clause_Name { get; set; }
        public int MaxScoreEachSection { get; set; }
        public double ReviseScoreEachSection { get; set; }
        public double REachClausePercentage { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
            
    }
}
