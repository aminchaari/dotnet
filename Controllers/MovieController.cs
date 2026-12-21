using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using AspCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace AspCoreFirstApp.Controllers
{
    [AllowAnonymous]
    [Route("Movie")]
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;

        public MovieController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpGet("Available/{genreId:int}")]
        public async Task<IActionResult> GetAvailableByGenre(int genreId, int page = 1, int pageSize = 10)
        {
            return View("List", await _movieService.GetAvailableMoviesByGenreAsync(genreId, page, pageSize));
        }

        [HttpGet("ByGenreId/{genreid:int}")]
        public async Task<IActionResult> GetMoviesByGenre(int genreid)
        {
            return View("List" , await _movieService.GetMoviesByGenreAsync(genreid));
        }

        [HttpGet("ByGenreName/{genreName}")]
        public async Task<IActionResult> GetMoviesByGenreNameAsync(string genreName)
        {
            return View("List" ,await _movieService.GetMoviesByGenreNameAsync(genreName));
        }

        [HttpGet("GetMovieListAsync")]
        public async Task<IActionResult> GetMovieListAsync()
        {
            return View("ListVm" , await _movieService.GetMovieListAsync());
        }

        [HttpGet("Search")]
        public async Task<IActionResult> Search(string? keyword, int? genreId, bool onlyAvailable = false)
        {
            return View("List", await _movieService.SearchAsync(keyword, genreId, onlyAvailable));
        }

        [HttpGet("AvailableBad/{genreId:int}")]
        public async Task<IActionResult> GetAvailableByGenreBad(int genreId, int page = 1, int pageSize = 10)
        {
            return View("List", await _movieService.GetAvailableMoviesByGenreBadAsync(genreId, page, pageSize));
        }

    }
}
