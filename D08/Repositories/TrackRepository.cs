using D08.Models;
using D08.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace D08.Repositories
{
    public class TrackRepository : ITrackRepository
    {

        private readonly AppDbContext _context;
        public TrackRepository(AppDbContext context) {
            _context = context;
        }

        public List<Track> GetAllTracks()
        {
            return _context.Tracks.ToList();
        }
        public Track? GetTrackById(int id)
        {
            return _context.Tracks.Include(t => t.Trainees).FirstOrDefault(t => t.Id == id);
        }
        public int Add(Track track)
        {
            _context.Tracks.Add(track);
            return _context.SaveChanges();
        }
        public int Update(Track track)
        {
            _context.Tracks.Update(track);
            return _context.SaveChanges();
        }
        public int Delete(int id)
        {
            var track = GetTrackById(id);
            if (track != null)
            {
                _context.Tracks.Remove(track);
                return _context.SaveChanges();
            }
            return 0;
        }

    }
}
