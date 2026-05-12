using System.ComponentModel.DataAnnotations;

namespace PinnacleBuildersDAL.Models
{
    public class AdminUser
    {
        [Key]
        [StringLength(50)]
        public string EmailId { get; set; }

        [Required]
        [StringLength(15)]
        public string Password { get; set; }
    }
}