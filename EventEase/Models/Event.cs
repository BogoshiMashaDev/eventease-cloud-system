using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Event : IValidatableObject
    {
        [Key]
        public int EventID { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Event Name")]
        public string EventName { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Description { get; set; }

        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        public Booking? Booking { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            DateTime minSqlDate = new DateTime(1753, 1, 1);

            if (StartDate < minSqlDate)
            {
                yield return new ValidationResult(
                    "Please select a valid Start Date.",
                    new[] { nameof(StartDate) });
            }

            if (EndDate < minSqlDate)
            {
                yield return new ValidationResult(
                    "Please select a valid End Date.",
                    new[] { nameof(EndDate) });
            }

            if (StartDate >= minSqlDate && EndDate >= minSqlDate && EndDate <= StartDate)
            {
                yield return new ValidationResult(
                    "End Date must be later than Start Date.",
                    new[] { nameof(EndDate) });
            }
        }
    }
}