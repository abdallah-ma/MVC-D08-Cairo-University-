using System.ComponentModel.DataAnnotations;

namespace D08.Models
{
    public class Course
    {
        public int Id { get; set; }

        public string Topic { get; set; }

        [Range(0, 100, ErrorMessage = "Value must be between 1 and 100")]
        public float Grade { get; set; }
    }
}
