using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SUP_CORE.EFModel
{
    public partial class SubMenuMaster : BaseModel
    {

        public SubMenuMaster()
        {
            this.UserAccessMasters = new List<UserAccessMaster>();
        }
        [Key]
        public int Id { get; set; }

        [Display(Name = "Level")]
        [Required(ErrorMessage = "Required")]
        public Nullable<int> SubMenuLevel { get; set; }
        [Display(Name = "Name")]
        [Required(ErrorMessage = "Required")]
        public string SubMenuName { get; set; }
        [Display(Name = "DispName")]
        [Required(ErrorMessage = "Required")]
        public string SubMenuNameDisp { get; set; }
        [Display(Name = "Icon")]
        [Required(ErrorMessage = "Required")]
        public string SubMenuIcon { get; set; }
        [Display(Name = "Description")]
        [Required(ErrorMessage = "Required")]
        public string SubMenuDescription { get; set; }
        [Display(Name = "URL")]
        [Required(ErrorMessage = "Required")]
        public string SubMenuURL { get; set; }
        [Display(Name = "Sequence")]
        [Required(ErrorMessage = "Required")]
        public Nullable<int> SubMenuSequence { get; set; }

        [ForeignKey("MainMenuMaster")]
        [Display(Name = "Main Menu")]
        [Required(ErrorMessage = "Required")]
        public int MainMenuMaster_Id { get; set; }
        public MainMenuMaster MainMenuMaster { get; set; }
        public virtual List<UserAccessMaster> UserAccessMasters { get; set; }
    }
}
