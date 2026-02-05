using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using StudentPortalSystem.Models;

namespace StudentPortalSystem.Models
{
    public class Student : IdentityUser
    {
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Full Name must be between 3 and 100 characters.")]
        [RegularExpression(@"^[a-zA-Z\s'.-]+$", ErrorMessage = "Full Name can contain only letters and spaces.")]
        public string FullName { get; set; } = null!;

        // Navigation
        public virtual ICollection<Enrollment>? Enrollments { get; set; }
    }
}