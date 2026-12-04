using System.ComponentModel.DataAnnotations;

namespace IT3047FinalProject.Models
{
    public class TaikoGroup
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(60)]
        public string City { get; set; } = string.Empty;

        [Required, StringLength(2)]
        public string State { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Url, StringLength(200)]
        public string? Website { get; set; }

        [EmailAddress, StringLength(100), Display(Name = "Contact Email")]
        public string? ContactEmail { get; set; }

        [Phone, StringLength(20), Display(Name = "Contact Phone")]
        public string? ContactPhone { get; set; }
    }
}
