using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class SupAuditDetail
    {
         [Key]
        public int Id { get; set; }
        public int? HeaderId { get; set; }
        [ForeignKey("SupAuditClauseMaster")]
        public int? ClauseName { get; set; }
        public virtual SupAuditClauseMaster SupAuditClauseMaster { get; set; }
        public string ClauseTag { get; set; }
        public string Description { get; set; }
        public string EvaluationCritera { get; set; }
        public int MaxScore { get; set; }
        public int? AchievedScore { get; set; }
        public int? Applicbility { get; set; }
        public string Remark { get; set; }
        public string CorrectiveAction { get; set; }
        public string Responsibility { get; set; }
        public string Status { get; set; }
        public DateTime? TargetDate { get; set; }
        public DateTime? DateOfClosure { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string IsAcceptable { get; set; }
        public int? RevisedScore { get; set; }
    }
}
