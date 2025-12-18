using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class StateMaster : BaseModel
    {
        public StateMaster()
        {
            this.VendorMasters = new List<VendorMaster>();
        }
        [Key]
        public int Id { get; set; }

        [Display(Name = "State Name")]
        [Required(ErrorMessage = "Required")]
        public string StateName { get; set; }

        [ForeignKey("CountryMaster")]
        [Required(ErrorMessage = "Required")]
        public int? CountryMaster_Id { get; set; }
        public virtual CountryMaster CountryMaster { get; set; }
        public virtual List<VendorMaster> VendorMasters { get; set; }
    }
}
