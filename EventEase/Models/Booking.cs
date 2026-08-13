using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Booking : IValidatableObject
    {
        [Key]
        public int BookingID { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Booking Number")]
        public string BookingNumber { get; set; } = string.Empty;

        [Display(Name = "Booking Date")]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        [Display(Name = "Booking Status")]
        public string BookingStatus { get; set; } = "Confirmed";

        [Required]
        [Display(Name = "Venue")]
        public int VenueID { get; set; }

        [Required]
        [Display(Name = "Event")]
        public int EventID { get; set; }

        [ForeignKey(nameof(VenueID))]
        public Venue? Venue { get; set; }

        [ForeignKey(nameof(EventID))]
        public Event? Event { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            DateTime minSqlDate = new DateTime(1753, 1, 1);

            if (BookingDate < minSqlDate)
            {
                yield return new ValidationResult(
                    "Please select a valid Booking Date.",
                    new[] { nameof(BookingDate) });
            }
        }
    }
}