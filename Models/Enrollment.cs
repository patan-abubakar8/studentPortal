using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentPortalSystem.Models
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }

        [Required]
        public string StudentId { get; set; } = null!;

        [ForeignKey(nameof(StudentId))]
        public virtual Student Student { get; set; } = null!;

        [Required]
        public int CourseId { get; set; }

        [ForeignKey(nameof(CourseId))]
        public virtual Course Course { get; set; } = null!;

        [Required]
        public int CourseScheduleId { get; set; }

        [ForeignKey(nameof(CourseScheduleId))]
        public virtual CourseSchedule CourseSchedule { get; set; } = null!;

        
        public DateTime EnrolledOn { get; set; } = DateTime.UtcNow;
    }
}