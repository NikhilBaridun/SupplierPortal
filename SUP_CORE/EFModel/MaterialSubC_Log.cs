using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class MaterialSubC_Log
    {
        [Key]
        public int Id { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public int? NumberOfRecords { get; set; }
        public string Status { get; set; }
    }
}
