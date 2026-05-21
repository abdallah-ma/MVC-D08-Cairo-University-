using D08.Models;

namespace D08.Repositories.Interfaces
{
    public interface ICourseRepository
    {

        Course GetCourseById(int id);

        List<Course> GetAllCourses();

        int Add(Course trainee);

        int Update(Course trainee);

        int Delete(int id);

    }
}
