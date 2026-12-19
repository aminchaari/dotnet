using System.Text.Json;
using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Data{
    public class ApplicationDbContext : DbContext 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();

        protected override void OnModelCreating(ModelBuilder modelBuilder){
            var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genres.json");
            var genres = JsonSerializer.Deserialize<List<Genre>>(
                    File.ReadAllText(path),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<Genre>();

            modelBuilder.Entity<Genre>().HasData(genres);

            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 1, Name = "Inception",    GenreId = 3, IsAvailable = true },
                new Movie { Id = 2, Name = "Gladiator",    GenreId = 1, IsAvailable = true },
                new Movie { Id = 3, Name = "Interstellar", GenreId = 3, IsAvailable = true }
            );
        }
    }
}
