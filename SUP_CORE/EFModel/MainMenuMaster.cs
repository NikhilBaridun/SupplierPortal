using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SUP_CORE.EFModel
{
    public partial class MainMenuMaster : BaseModel
    {
        public  MainMenuMaster()
        {
            this.SubMenuMaster = new List<SubMenuMaster>();
            this.UserAccessMasters = new List<UserAccessMaster>();
        }
        [Key]
        public int Id { get; set; }

        [Display(Name = "Name")]
        [Required(ErrorMessage = "Required")]
        public string MenuName { get; set; }

        [Display(Name = "Icon")]
        [Required(ErrorMessage = "Required")]
        public string MenuIcon { get; set; }

        [Display(Name = "Description")]
        [Required(ErrorMessage = "Required")]
        public string MenuDescription { get; set; }

        [Display(Name = "URL")]
        //[Required(ErrorMessage = "Required")]
        public string MenuURL { get; set; }

        [Display(Name = "Sequence")]
        [Required(ErrorMessage = "Required")]
        public Nullable<int> MenuSequence { get; set; }

        public virtual List<SubMenuMaster> SubMenuMaster { get; set; }
        public virtual List<UserAccessMaster> UserAccessMasters { get; set; }


    }
}
