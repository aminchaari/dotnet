using AspCoreFirstApp.Models;
using AspCoreFirstApp.ViewModels;

namespace AspCoreFirstApp.Services
{
    public interface IGenreService
    {
        Task<IEnumerable<Genre>> GetAllGenresAsync();

        Task CreateGenreAsync(Genre genre);

        Task<IEnumerable<GenreMovieCountViewModel>> GetMovieCountByGenreAsync();

        Task<bool> CanDeleteGenreAsync(int genreId);

    }
}