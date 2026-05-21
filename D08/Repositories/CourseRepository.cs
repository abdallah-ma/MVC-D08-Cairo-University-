using D08.Models;
using D08.Repositories.Interfaces;

namespace D08.Repositories
{
    public class CourseRepository : ICourseRepository
    {

        private readonly AppDbContext _context;

        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Course> GetAllCourses()
        {
            return _context.Courses.ToList();
        }

        public Course GetCourseById(int id)
        {
            return _context.Courses.Find(id);
        }

        public int Add(Course course)
        {
            _context.Courses.Add(course);
            return _context.SaveChanges();

        }
        

        public int Update(Course course)
        {
            _context.Courses.Update(course);
            return (_context.SaveChanges());
        }

        public int Delete(int id)
        {
            _context.Courses.Remove(_context.Courses.Find(id));
            return _context.SaveChanges();
        }


    }
}
