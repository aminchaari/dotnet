using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers
{
    [Route("Customer")]
    public class CustomerController : Controller
    {
        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            // TODO: replace with ICustomerService
            throw new NotImplementedException();
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            // TODO: populate membership types via ICustomerService
            return View();
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name", "Email", "MembershipTypeId")] Customer customer)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return View(customer);
            }

            // TODO: replace with ICustomerService
            return RedirectToAction(nameof(Index));
        }
    }
}
