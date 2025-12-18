using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class CurrencyMaster : BaseModel
    {
        public CurrencyMaster()
        {
            this.VendorMasters = new List<VendorMaster>();
        }
        [Key]
        public int Id { get; set; }

        [Required]
        public string CurrencyName { get; set; }
        public string Sign { get; set; }
        public virtual List<VendorMaster> VendorMasters { get; set; }
    }
}
