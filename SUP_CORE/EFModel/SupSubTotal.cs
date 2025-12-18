using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class SupSubTotal
    {
         [Key]
        public int Id { get; set; }
        public int? HeaderId { get; set; }
        [ForeignKey("SupAuditClauseMaster")]
        public int ClauseName { get; set; }
        public virtual SupAuditClauseMaster SupAuditClauseMaster { get; set; }
        public int SubTotalAcheivedScore { get; set; }
        public int SubTotalMaxScore { get; set; }
        public DateTime? CreaetdDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public int? SubTotalRevisedScore { get; set; }
    }
    
}
