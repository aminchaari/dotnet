using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenericRepository<Genre, ApplicationDbContext> _genreRepo;

        public GenreService(IGenericRepository<Genre, ApplicationDbContext> genreRepo)
        {
            _genreRepo = genreRepo;
        }

        public async Task<IEnumerable<Genre>> GetAllGenresAsync()
        {
            return await _genreRepo.GetAllAsync();
        }

        public async Task<IEnumerable<GenreMovieCountViewModel>> GetMovieCountByGenreAsync() 
        {
            return await _genreRepo.Query()
                .Select( m => new GenreMovieCountViewModel{
                    GenreName = m.Name,
                    MovieCount = m.Movies.Count()
                })
                .OrderByDescending( x=> x.MovieCount)
                .ToListAsync();
        }

        public async Task<bool> CanDeleteGenreAsync(int genreId) {
            var genre = await _genreRepo.Query()
                    .AsNoTracking()
                    .Include(m => m.Movies)
                    .FirstOrDefaultAsync(g => g.Id == genreId);
            if (genre == null) { return false;}
            return (genre.Movies.Count == 0);
        }

        public Task<bool> DeleteGenreAsync(int genreId) => throw new NotImplementedException();

        public async Task CreateGenreAsync(Genre genre)
        {
            await _genreRepo.AddAsync(genre);
            await _genreRepo.SaveChangesAsync();
        }
    }
}
