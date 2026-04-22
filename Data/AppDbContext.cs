using tp4.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
namespace tp4.Data
{
    public class AppDbContext : DbContext
    {
       
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }

        public void SeedData()
        {
            if (!Genres.Any())
            {
                Genres.AddRange(
                    new Genre { Name = "Action" },
                    new Genre { Name = "Comedy" },
                    new Genre { Name = "Drama" }
                );
                SaveChanges();
            }
            if (!Movies.Any())
            {
                var genre = Genres.FirstOrDefault(genre => genre.Id == 1);
                if (genre != null)
                {
                    Movies.Add(new Movie { Title = "Inception", GenreId = genre.Id });
                    SaveChanges();
                }
            }
        }
    }
}
