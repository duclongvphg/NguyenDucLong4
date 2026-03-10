namespace FestivalManagement.Models
{
    public class FestivalViewModel
    {
        public string FestivalName { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public string Location { get; set; } = string.Empty;

        public string OrganizerName { get; set; } = string.Empty;

        public string OrganizerType { get; set; } = string.Empty;
    }
}