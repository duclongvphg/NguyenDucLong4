using System.ComponentModel.DataAnnotations;

namespace FestivalManagement.Models
{
    public class Organizer
    {
        public int OrganizerId { get; set; }

    [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Type is required")]
        [StringLength(50, ErrorMessage = "Type cannot exceed 50 characters")]
        public string Type { get; set; } = string.Empty;

        [Range(1, 50, ErrorMessage = "Experience must be between 1 and 50 years")]
        public int Experience { get; set; }

       
        public ICollection<Festival> Festivals { get; set; } = new List<Festival>();
    }

}
