using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FestivalManagement.Models
{
    public class Festival
    {
        public int FestivalId { get; set; }

    [Required(ErrorMessage = "Festival name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Location is required")]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

    
        public int OrganizerId { get; set; }

      
        public Organizer? Organizer { get; set; }
    }

}
