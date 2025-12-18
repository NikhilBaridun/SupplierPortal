using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.EFModel
{
    public class NewSupplier
    {
        [Key]
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string UserID { get; set; }
        [Required(ErrorMessage = "Enter SupplierName")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Enter Email")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string EmailID { get; set; }
        [Required(ErrorMessage = "Enter Address")]
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Address4 { get; set; }
        [Required(ErrorMessage = "Enter ZipCode")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Zip Code must be 6 digits.")]
        public string ZipCode { get; set; }
        [Required(ErrorMessage = "Enter City")]
        public string City { get; set; }
        [Required(ErrorMessage = "Enter State")]
        public string State { get; set; }
        [Required(ErrorMessage = "Enter Country")]
        public string Country { get; set; }
        public string Password { get; set; }
        public bool Active { get; set; }
        public bool? IsDelete { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
    }
}
