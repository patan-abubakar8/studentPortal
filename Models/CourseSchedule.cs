using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentPortalSystem.Models
{
    public class CourseSchedule : IValidatableObject
    {
        [Key]
        public int CourseScheduleId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [ForeignKey(nameof(CourseId))]
        public virtual Course Course { get; set; } = null!;

        [Required(ErrorMessage = "Date is required.")]
        [DataType(DataType.Date)]
        public DateOnly Date { get; set; }

        [Required(ErrorMessage = "Start time is required.")]
        [DataType(DataType.Time)]
        public TimeOnly StartTime { get; set; }

        [Required(ErrorMessage = "End time is required.")]
        [DataType(DataType.Time)]
        public TimeOnly EndTime { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndTime <= StartTime)
            {
                yield return new ValidationResult(
                    "End time must be greater than start time.",
                    new[] { nameof(EndTime) }
                );
            }

            
            if (Date < DateOnly.FromDateTime(DateTime.Now))
            {
                yield return new ValidationResult("Date cannot be in the past.", 
                                        new[] { nameof(Date) });
            }
        }
    }
}