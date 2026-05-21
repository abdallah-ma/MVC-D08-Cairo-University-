using D08.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace D08
{
    public class AppDbContext : IdentityDbContext<Client>
    {

        public AppDbContext(DbContextOptions options) : base(options)
        { 
            

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TraineeCourse>()
                .HasKey(tc => new { tc.TraineeId, tc.CourseId });
           
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Trainee> Trainees { get; set; }

        public DbSet<Track> Tracks { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<TraineeCourse> TraineeCourses { get; set; }

    }
}
