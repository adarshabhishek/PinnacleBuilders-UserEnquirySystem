using System.ComponentModel.DataAnnotations;

namespace PinnacleBuildersMVC.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(35)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(35)]
        public string LastName { get; set; }

        [Required]
        [StringLength(50)]
        [EmailAddress]
        public string EmailId { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{10}$",
            ErrorMessage = "Enter valid 10 digit number")]
        public string Phone { get; set; }

        [Required]
        [StringLength(35)]
        public string Location { get; set; }

        [Required]
        [StringLength(35)]
        public string Property_Type { get; set; }
    }
}