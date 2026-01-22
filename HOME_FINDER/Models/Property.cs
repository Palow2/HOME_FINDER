using System.ComponentModel.DataAnnotations;

namespace HOME_FINDER.Models
{
    public class Property
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(100)]
        public string Location { get; set; }

        [Range(0, 999999999)]
        public decimal Price { get; set; }

        [Range(1, 50)]
        public int Rooms { get; set; }

        [StringLength(50)]
        public string Type { get; set; }

        public string? ImageUrl { get; set; }

        // FK to Agent
        public int AgentId { get; set; }
        public Agent? Agent { get; set; } // navigation
    }
}
