using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Data;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Controllers
{
    [Route("Genre")]
    public class GenreController : Controller
    {
        private readonly ApplicationDbContext _db;
        public GenreController(ApplicationDbContext db) => _db = db;

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index() {
            return View(await _db.Genres.AsNoTracking().ToListAsync());
        }

        [HttpGet("Create")]
        public IActionResult Create() => View();

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid) return View(genre);

            _db.Genres.Add(genre);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}