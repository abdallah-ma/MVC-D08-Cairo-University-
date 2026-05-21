namespace D08.Models
{
    public class Track
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public IEnumerable<Trainee>? Trainees { get; set; } 



    }
}
