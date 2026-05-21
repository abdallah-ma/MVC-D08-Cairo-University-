using D08.Models;
using D08.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace D08.Repositories
{
    public class TraineeRepository : ITraineeRepository
    {

        private readonly AppDbContext _context;

        public TraineeRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Trainee> GetAllTrainees()
        {
            return _context.Trainees.ToList();
        }

        public Trainee GetTraineeById(int id)
        {
            return _context.Trainees
                .Include(t => t.TraineeCourses)
                .ThenInclude(tc => tc.Course)
                .FirstOrDefault(t => t.Id == id);
        }

        public int Add(Trainee trainee)
        {
            _context.Trainees.Add(trainee);
            return _context.SaveChanges();
            
        }

        public int Update(Trainee trainee)
        {
            _context.Trainees.Update(trainee);
            return (_context.SaveChanges());
        }

        public int Delete(int id)
        {
            var trainee = _context.Trainees.Find(id);
            if (trainee != null)
            {
                _context.Trainees.Remove(trainee);
                return _context.SaveChanges();
            }
            return 0;
        }

        public int AssignCourseToTrainee(int traineeId , int courseId , int grade)
        {

            _context.TraineeCourses.Add(new TraineeCourse
            {
                TraineeId = traineeId,
                CourseId = courseId,
                Grade = grade
            });

            return _context.SaveChanges();
        }
    }
}
