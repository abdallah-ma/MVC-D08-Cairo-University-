namespace D08.Models
{
    public class TraineeCourse
    {

        public int TraineeId { get; set; }

        public int CourseId { get; set; }

        public float Grade { get; set; }

        public Trainee? Trainee { get; set; }

        public Course? Course { get; set; }

    }
}
