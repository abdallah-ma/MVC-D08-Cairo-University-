using D08.Models;

namespace D08.Repositories.Interfaces
{
    public interface ITrackRepository
    {
        Track GetTrackById(int id);

        List<Track> GetAllTracks();

        int Add(Track trainee);

        int Update(Track trainee);

        int Delete(int id);

    }
}
