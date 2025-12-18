using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class SupAuditClauseDetail
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Select Clause Name")]
        [ForeignKey("SupAuditClauseMaster")]
        public int? ClauseName { get; set; }
        public virtual SupAuditClauseMaster SupAuditClauseMaster { get; set; }
        [Required(ErrorMessage = "Select Clause Tag")]
        public string ClauseTag { get; set; }
        [Required(ErrorMessage = "Enter Description")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Enter Evaluation Critera")]
        public string EvaluationCritera { get; set; }
        [Required(ErrorMessage = "Enter MaxScore")]
        public int MaxScore { get; set; }
        public int? AchievedScore { get; set; }
        public int? Applicbility { get; set; }
        public string Remark { get; set; }
        public bool? Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public virtual List<AuditClauseDetail> AuditDetail { get; set; }

    }
    public class AuditClauseDetail {
        public int Id { get; set; }
        public int? ClauseName { get; set; }
        public string ClauseTag { get; set; }
        public string Description { get; set; }
        public string EvaluationCritera { get; set; }
        public int MaxScore { get; set; }
        public int? AchievedScore { get; set; }
        public int? Applicbility { get; set; }
        public string Remark { get; set; }
    }   

}
