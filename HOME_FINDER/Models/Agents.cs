using System.ComponentModel.DataAnnotations;
namespace HOME_FINDER.Models
{
    public class Agent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        public string FullName => FirstName + " " + LastName;


        [Required]
        [EmailAddress]
        public string Email { get; set; }

        // 🚨 FIX: Made UserId nullable (string?) to pass initial ModelState check.
        public string? UserId { get; set; }    // Linked to IdentityUser

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Agent";

        [Phone]
        public string? PhoneNumber { get; set; }

        public ICollection<Property>? Properties { get; set; }
    }
}