using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers
{
    [Route("Movie")]
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;

        public MovieController(ApplicationDbContext db) => _db = db;

        private async Task PopulateGenresAsync(int? selectedGenreId = null)
        {
            var genres = await _db.Genres.AsNoTracking().ToListAsync();
            ViewBag.Genres = new SelectList(genres, "Id", "Name", selectedGenreId);
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 5;

            ViewBag.CurrentSort = sortOrder;
            ViewBag.IdSort = string.IsNullOrEmpty(sortOrder) || sortOrder == "id_asc" ? "id_desc" : "id_asc";
            ViewBag.NameSort = sortOrder == "name_asc" ? "name_desc" : "name_asc";
            ViewBag.GenreSort = sortOrder == "genre_asc" ? "genre_desc" : "genre_asc";

            IQueryable<Movie> query = _db.Movies
                .Include(m => m.genre)
                .AsNoTracking();

            query = sortOrder switch
            {
                "id_desc"    => query.OrderByDescending(m => m.Id),
                "name_asc"   => query.OrderBy(m => m.Name),
                "name_desc"  => query.OrderByDescending(m => m.Name),
                "genre_asc"  => query.OrderBy(m => m.genre!.Name),
                "genre_desc" => query.OrderByDescending(m => m.genre!.Name),
                _            => query.OrderBy(m => m.Id)
            };

            int totalCount = await query.CountAsync();
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
            if (page > totalPages) page = totalPages;

            var movies = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = totalPages;

            return View(movies);
        }

        [HttpGet("details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _db.Movies
                .Include(m => m.genre)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound("Film introuvable");
            return View(movie);
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            await PopulateGenresAsync();
            return View();
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            if (!ModelState.IsValid)
            {
                await PopulateGenresAsync(movie.GenreId);
                return View(movie);
            }

            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie == null) return NotFound("Film introuvable");

            await PopulateGenresAsync(movie.GenreId);
            return View(movie);
        }

        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie movie)
        {
            if (id != movie.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                await PopulateGenresAsync(movie.GenreId);
                return View(movie);
            }

            _db.Movies.Update(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _db.Movies
                .Include(m => m.genre)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound("Film introuvable");
            return View(movie);
        }

        [HttpPost("Delete/{id:int}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie == null) return NotFound("Film introuvable");

            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
