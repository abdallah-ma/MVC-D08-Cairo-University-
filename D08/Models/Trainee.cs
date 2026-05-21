using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace D08.Models
{
    public enum Gender
    {
        Male,
        Female
    }
    public class Trainee
    {

        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public Gender Gender { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [RegularExpression(@"^\d{11}$", ErrorMessage = "The field must be exactly 11 digits.") ]
        public string MobileNo { get; set; }

        public DateOnly BirthDate { get; set; }

        [ForeignKey("Trk")]
        public int TrackId { get; set; }


        public Track Trk { get; set; }
        public List<TraineeCourse> TraineeCourses { get; set; }


    }
}
