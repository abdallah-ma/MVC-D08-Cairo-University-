using D08.Models;
using System.ComponentModel.DataAnnotations;

namespace D08.ViewModel
{
    public class TraineeCourseViewModel
    {

        [Required]
        public string Name { get; set; }

        public Gender Gender { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [RegularExpression(@"^\d{11}$", ErrorMessage = "The field must be exactly 11 digits.")]
        public string MobileNo { get; set; }

        public DateOnly BirthDate { get; set; }

        public List<Course> Course { get; set; }

    }
}
