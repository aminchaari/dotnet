using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepo;

        public MovieService(IMovieRepository movieRepo )
        {
            _movieRepo = movieRepo;
        }

        public async Task<IEnumerable<Movie>> GetMoviesByGenreNameAsync(string genreName)
        {
            return await _movieRepo.Query()
                .Include(m => m.genre)
                .Where(m => m.genre!.Name == genreName)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId)
        {
            return await _movieRepo.GetByGenreAsync(genreId);
        }

        public async Task<IEnumerable<Movie>> GetAllMoviesOrderedByNameAsync()
        {
            return await _movieRepo.Query()
                .Include(m => m.genre)
                .OrderBy(m => m.Name)
                .ThenBy(m => m.genre.Name)
                .ToListAsync();
        }
    
        public async Task<IEnumerable<Movie>> GetAvailableMoviesByGenreAsync(int genreId, int page = 1, int pageSize = 10)
        {
            return await _movieRepo.Query()
                .AsNoTracking()
                .Include(m => m.genre)
                .Where(m => m.GenreId == genreId && m.IsAvailable)
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<MovieListItemViewModel>> GetMovieListAsync()
        {
            return await _movieRepo.Query()
                .Select(m => new MovieListItemViewModel {
                    Name = m.Name,
                    GenreName = m.genre!.Name,
                    IsAvailable = m.IsAvailable
                }).ToListAsync();
        }

        public async Task<IEnumerable<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable)
        {
            IQueryable<Movie> query = _movieRepo.Query()
                .AsNoTracking()
                .Include(m => m.genre);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim().ToLower();
                query = query.Where(m => m.Name.ToLower().Contains(k));
            }

            if (genreId.HasValue)
            {
                query = query.Where(m => m.GenreId == genreId.Value);
            }

            if (onlyAvailable)
            {
                query = query.Where(m => m.IsAvailable);
            }

            return await query.OrderBy(m => m.Name).ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetAvailableMoviesByGenreBadAsync(int genreId, int page = 1, int pageSize = 10)
        {
            // volontairement
            var all = await _movieRepo.Query()
                .AsNoTracking()
                .Include(m => m.genre)
                .ToListAsync();

            return all
                .Where(m => m.GenreId == genreId && m.IsAvailable)
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }
    }
}
