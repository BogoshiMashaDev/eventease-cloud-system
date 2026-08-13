namespace EventEase.Models
{
    public class BookingSearchViewModel
    {
        public int BookingID { get; set; }
        public string BookingNumber { get; set; } = string.Empty;
        public string BookingStatus { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }

        public string VenueName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;

        public string EventName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}