using System.ComponentModel.DataAnnotations;

namespace PinnacleBuildersMVC.Models
{
    public class Admin
    {
        [Required]
        [EmailAddress]
        public string EmailId { get; set; }

        [Required]
        [StringLength(15)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}