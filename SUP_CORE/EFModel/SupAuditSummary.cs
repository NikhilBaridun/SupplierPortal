using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class SupAuditSummary
    {
        public int? Id { get; set; }
        public string SupplierName { get; set; }
        public string ProdCatName { get; set; }
        public string DocumentNo { get; set; }
        public string RevisionNo { get; set; }
        public string SupplierAddress { get; set; }
        public string MobileNo { get; set; }
        public string ContactPerson { get; set; }
        public string AuditiesName { get; set; }
        public string AuditorName { get; set; }
        public string sDate { get; set; }
        public string AssessmentDate { get; set; }
        public string Email { get; set; }
        public string Purchaser { get; set; }
        public string PurchaserEmail { get; set; }
        public int MaxScoreTotal { get; set; }
        public double AchivedScoreTotal { get; set; }
        public double FinalPercentage { get; set; }
        public string EnggManager { get; set; }
        public string QualityManager { get; set; }
        public string ConclusionRemark { get; set; }
        public int SupMasterId { get; set; }
        public string Grade { get; set; }
        public List<AuditSummaryDetail> AuditSummaryList { get; set; }
    }
    public class AuditSummaryDetail {
        public int Id { get; set; }
        public int serialNumber { get; set; }
        public string Clause_Name { get; set; }
        public int? ClauseId { get; set; }
        public int MaxScoreEachSection { get; set; }
        public double AchivedScoreEachSection { get; set; }
        public int MaxScoreTotal { get; set; }
        public double AchivedScoreTotal { get; set; }
        public double EachClausePercentage { get; set; }
        public double FinalPercentage { get; set; }
        //public int ManualAppClauseNo { get; set; }
    }
}
