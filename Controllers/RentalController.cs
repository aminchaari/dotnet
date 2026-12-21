using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using AspCoreFirstApp.ViewModels;

namespace AspCoreFirstApp.Controllers
{
    [Route("Rental")]
    public class RentalController : Controller
    {
        private readonly IRentalService _rentalService;
        private readonly UserManager<ApplicationUser> _userManager;

        public RentalController(IRentalService rentalService, UserManager<ApplicationUser> userManager)
        {
            _rentalService = rentalService;
            _userManager = userManager;
        }

        private async Task<ApplicationUser?> GetCurrentUserAsync()
        {
            var userId = _userManager.GetUserId(User);
            return userId == null ? null : await _userManager.FindByIdAsync(userId);
        }

        [HttpGet("")]
        [HttpGet("Last/{customerId:int}/{n:int}")]
        public async Task<IActionResult> GetLastRentalCustomer(int customerId,int n)
        {
            return View("List", await _rentalService.GetLastRentalsAsync(customerId, n));
        }

        [HttpGet("Most/{top:int}")]
        public async Task<IActionResult> GetMostRentedMovie(int top)
        {
            return View("ListVm", await _rentalService.GetMostRentedMoviesAsync(top));
        }

        [HttpGet("Never")]
        public async Task<IActionResult> GetNeverRetnedMovies()
        {
            return View("ListN", await _rentalService.GetNeverRentedMoviesAsync());
        }

        [HttpGet("Average")]
        public async Task<IActionResult> GetAveragePerCustomer()
        {
            return Content((await _rentalService.GetAverageRentalsPerCustomerAsync()).ToString());
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("History/{customerId:int}")]
        public async Task<IActionResult> GetRentalHistory(int customerId)
        {
            return View("History", await _rentalService.GetRentalHistoryAsync(customerId));
        }

        [Authorize]
        [HttpPost("Louer/{movieId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Louer(int movieId)
        {
            var user = await GetCurrentUserAsync();
            if (user?.CustomerId == null)
            {
                TempData["Error"] = "Ce compte n'a pas de client associé.";
                return RedirectToAction(nameof(MesLocations));
            }

            var result = await _rentalService.RentMovieAsync(user.CustomerId.Value, movieId);
            TempData[result.Success ? "Success" : "Error"] = result.Message;
            return RedirectToAction(nameof(MesLocations));
        }

        [Authorize]
        [HttpGet("MesLocations")]
        public async Task<IActionResult> MesLocations()
        {
            var user = await GetCurrentUserAsync();
            if (user?.CustomerId == null)
                return View("MesLocations", Enumerable.Empty<RentalDetailsViewModel>());

            return View("MesLocations", await _rentalService.GetMyRentalsAsync(user.CustomerId.Value));
        }

        [Authorize]
        [HttpGet("DetailsBad/{id:int}")]
        public async Task<IActionResult> DetailsBad(int id)
        {
            var details = await _rentalService.GetRentalDetailsInsecureAsync(id);
            if (details == null) return NotFound();
            return View("Details", details);
        }

        [Authorize]
        [HttpGet("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var user = await GetCurrentUserAsync();
            if (user?.CustomerId == null) return NotFound();

            var details = await _rentalService.GetRentalDetailsAsync(id, user.CustomerId.Value);
            if (details == null) return NotFound();
            return View(details);
        }
    }
}