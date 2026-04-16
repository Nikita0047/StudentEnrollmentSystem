using System.ComponentModel.DataAnnotations;

namespace StudentEnrollmentApp.Models
{
    public class Students
    {
        public int StudentID { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50)]
        [Display(Name = "First Name")]
        public required string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public required string LastName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100)]
        public string Email { get; set; }
        
        
        public int? CourseID { get; set; }

        // Extra properties for display in lists
        public string? CourseName { get; set; }
        public int? Credits { get; set; }
    }
}
