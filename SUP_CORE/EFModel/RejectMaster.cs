using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class RejectMaster : BaseModel
    {
        [Key]
        public int Id { get; set; } 
        public string RCode { get; set; } 
        public string RReason { get; set; } 

    }
}
