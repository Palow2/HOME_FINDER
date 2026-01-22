using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HOME_FINDER.Models
{
    public class Messages
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "First Name")]
        public string First_Name { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Last Name")]
        public string Last_Name { get; set; }

        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; }

        [Required, StringLength(200)]
        public string Subject { get; set; }

        [Required, StringLength(1000)]
        [Display(Name = "Message")]
        public string MessageText { get; set; } // renamed to avoid conflicts
    }
}

