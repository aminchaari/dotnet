using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Repositories
{
    public class MovieRepository
        : GenericRepository<Movie, ApplicationDbContext>,
          IMovieRepository
    {
        public MovieRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<Movie>> GetByGenreAsync(int genreId)
        {
            return await _dbSet
                .Include(m => m.genre)
                .Where(m => m.GenreId == genreId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetAvailableAsync()
        {
            return await _dbSet
                .Include(m => m.genre)
                .Where(m => m.IsAvailable)
                .ToListAsync();
        }
    }
}