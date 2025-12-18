using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;


namespace SUP_CORE.EFModel
{
    public partial class UserAccessMaster : BaseModel
    {
       
        [Key]
        public int Id { get; set; }
        public int? RoleId { get; set; }

        [ForeignKey("UserMaster")]
        [Display(Name = "UserName")]
        public int? UserMaster_Id { get; set; }
        public virtual UserMasters UserMaster { get; set; }

        //[ForeignKey("MainMenuMaster")]
        [Display(Name = "Menu Name")]
        public int MainMenuMaster_Id { get; set; }
        public virtual List<MainMenuMaster> MainMenuMaster { get; set; }

        //[ForeignKey("SubMenuMaster")]

        [Display(Name = "SubMenu Name")]
        public int SubMenuMaster_Id { get; set; }
        public virtual List<SubMenuMaster> SubMenuMaster { get; set; }

    }
}
