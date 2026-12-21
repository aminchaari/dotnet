using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;

namespace AspCoreFirstApp.Controllers
{
    [Route("Genre")]
    public class GenreController : Controller
    {

        public readonly IGenreService _genreService;

        public GenreController(IGenreService genreService) {
            _genreService = genreService;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            return View(await _genreService.GetAllGenresAsync());
        }

        [HttpGet("MovieCount")]
        public async Task<IActionResult> GetMovieCountByGenreAsync()
        {
            return View ("List" , await _genreService.GetMovieCountByGenreAsync());
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("Deletable/{genreid:int}")]
        public async Task<IActionResult> CanDeleteGenre(int genreid)
        {
            return Content((await _genreService.CanDeleteGenreAsync(genreid)).ToString());
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid)
                return View(genre);

            await _genreService.CreateGenreAsync(genre);
            return Redirect("/Genre/MovieCount");
        }
    }
}