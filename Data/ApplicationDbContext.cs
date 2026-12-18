using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Data{
    public class ApplicationDbContext : DbContext 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();

        protected override void OnModelCreating(ModelBuilder modelBuilder){
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1 , Name = "Action"} ,
                new Genre { Id = 2 , Name = "Drama"} ,
                new Genre { Id = 3 , Name = "Comedia"}
            );
            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 1 , Name = "Fast & Furious" , GenreId = 1} ,
                new Movie { Id = 2 , Name = "Queen" , GenreId = 2} ,
                new Movie { Id = 3 , Name = "Mr Bean" , GenreId = 3}
            );
        }
    }
}
