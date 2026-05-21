using D08.Models;

namespace D08.Repositories.Interfaces
{
    public interface ITraineeRepository
    {

        Trainee GetTraineeById(int id);

        List<Trainee> GetAllTrainees();

        int Add(Trainee trainee);

        int Update(Trainee trainee);

        int Delete(int id);

        int AssignCourseToTrainee(int traineeId , int courseId , int grade);

    }
}
