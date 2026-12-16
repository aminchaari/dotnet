using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.ViewModels;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers
{
    [Route("Reservation")]
    public class ReservationController : Controller
    {
        [HttpGet("")]
        [HttpGet("Index")]
        public IActionResult Index()
        {
            var viewModel = new MovieCustomerViewModel
            {
                Movie = new Movie { Id = 1, Name = "Movie 1" },
                Customers = new List<Customer>
                {
                    new Customer { Id = 1, Name = "Amin" },
                    new Customer { Id = 2, Name = "Sara" }
                }
            };

            return View(viewModel);
        }
    }
}