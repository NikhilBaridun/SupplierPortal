using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public partial class RoleMasters : BaseModel
    {
        public RoleMasters()
        {
            this.UserMasters = new List<UserMasters>();
        }
        [Key]
        public int Id { get; set; }
        public string Role { get; set; }
        public virtual List<UserMasters> UserMasters { get; set; }
    }
}
