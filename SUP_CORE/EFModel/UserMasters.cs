using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public partial class UserMasters : BaseModel
    {
        public UserMasters()
        {
            this.UserAccessMasters = new List<UserAccessMaster>();
        }
        [Key]
        public int Id { get; set; }

        [ForeignKey("RoleMasters")]
        public int? RoleId { get; set; }
        public virtual RoleMasters RoleMasters { get; set; }

        [Required(ErrorMessage = "Required")]
        public string UserID { get; set; }
        [Required(ErrorMessage = "Required")]
        public string UserName { get; set; }

        public int? ENGId { get; set; }
        public string EmailID { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Address4 { get; set; }
        public string ZipCode { get; set; }
        public string City { get; set; }
        public string TokenId { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        [Required(ErrorMessage = "Required")]
        public string Password { get; set; }
        public string PAN { get; set; }
        public bool Active { get; set; }
        public DateTime? LoginFirstDT { get; set; }
        public DateTime? PRestTimePunch { get; set; }
        public int? OTP { get; set; }

        public int? AttemptCount { get; set; }
        public virtual List<UserAccessMaster> UserAccessMasters { get; set; }
        
        public bool? Is_Locked { get; set; } = false;
        public bool? Is_RTLocked { get; set; } = false;
        public bool? Is_OTLocked { get; set; } = false;
        public string Status { get; set; }
        public string PO { get; set; }
    }
}
