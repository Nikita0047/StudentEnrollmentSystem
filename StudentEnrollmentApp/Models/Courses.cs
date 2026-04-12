using System.ComponentModel.DataAnnotations;

namespace StudentEnrollmentApp.Models
{
    public class Courses
    {
        public int CourseID { get; set; }

        [Required(ErrorMessage = "Course name is required.")]
        [StringLength(100)]
        [Display(Name = "Course Name")]
        public required string CourseName { get; set; }

        [Required(ErrorMessage = "Credits are required.")]
        [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10.")]
        public int Credits { get; set; }

        [Display(Name = "Enrolled Students")]
        public int EnrolledCount { get; set; }
    }
}
