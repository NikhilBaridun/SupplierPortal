using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_CORE.DTO
{
    public class VendDTO
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime? ESTdate { get; set; }
        public string NameContact { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public int? CountryMaster_Id { get; set; }
        public string StateName { get; set; }
        public string CountryName { get; set; }
        public string CurrencyNames { get; set; }
        public int? StateMaster_Id { get; set; }
        public string CreatedBy { get; set; }
        public string BEmail { get; set; }
        public int? SID { get; set; }
        public string Status { get; set; }
        public string BRemarks { get; set; }
    }
}
