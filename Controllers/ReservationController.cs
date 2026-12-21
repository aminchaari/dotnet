using Microsoft.AspNetCore.Mvc;

namespace AspCoreFirstApp.Controllers
{
    [Route("Reservation")]
    public class ReservationController : Controller
    {
        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            // TODO: replace with ICustomerService
            throw new NotImplementedException();
        }
    }
}
