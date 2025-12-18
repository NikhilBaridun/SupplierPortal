using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class POUpload : BaseModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string ItemCode { get; set; }
        public string DrwNo { get; set; }

        public string UserName { get; set; } 




    }
}
