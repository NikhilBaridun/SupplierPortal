using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class CountryMaster : BaseModel 
    {
        public CountryMaster()
        {
            this.StateMasters = new List<StateMaster>();
            this.VendorMasters = new List<VendorMaster>();
        }
        [Key]
        public int Id { get; set; }

        [Display(Name = "Name")]
        [Required(ErrorMessage = "Required")]
        public string CountryName { get; set; }
        public virtual List<StateMaster> StateMasters { get; set; }
        public virtual List<VendorMaster> VendorMasters { get; set; }

    }
}
