using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class V_DueChart
    {
        [Key]
    
        public string Label { get; set; }
        public int Occurence { get; set; }
    }
}
