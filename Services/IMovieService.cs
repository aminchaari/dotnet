using AspCoreFirstApp.Models;
using AspCoreFirstApp.ViewModels;

namespace AspCoreFirstApp.Services
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetMoviesByGenreNameAsync(string genreName);

        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId);

        Task<IEnumerable<Movie>> GetAllMoviesOrderedByNameAsync();

        Task<IEnumerable<Movie>> GetAvailableMoviesByGenreAsync(int genreId, int page = 1, int pageSize = 10);

        Task<IEnumerable<MovieListItemViewModel>> GetMovieListAsync();

        Task<IEnumerable<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable);

        Task<IEnumerable<Movie>> GetAvailableMoviesByGenreBadAsync(int genreId, int page = 1, int pageSize = 10);

    }
}
