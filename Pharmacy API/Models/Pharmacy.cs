using System.ComponentModel.DataAnnotations;

namespace Pharmacy_API.Models
{
    public class Pharmacy
    {
        [Key]
        public int PharmacyID { get; set; }

        public string PharmacyName { get; set; }
        public string ContactInfo { get; set; }
        public string Location { get; set; }
    }
}
