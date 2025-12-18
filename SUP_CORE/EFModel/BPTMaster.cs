using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class BPTMaster : BaseModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Code { get; set; }
        [Required]
        public string Type { get; set; }

    }
}
