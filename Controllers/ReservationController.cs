using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.ViewModels;

namespace AspCoreFirstApp.Controllers
{
    [Route("Reservation")]
    public class ReservationController : Controller
    {
        private readonly RentalDbContext _db;

        public ReservationController(RentalDbContext db) => _db = db;

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var customers = await _db.Customers
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new MovieCustomerViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    MembershipType = c.MembershipType!.Name,
                    DiscountPercent = c.MembershipType.DiscountPercent
                })
                .ToListAsync();

            return View(customers);
        }
    }
}

/* SQL output 
    SELECT [c].[Id], [c].[Name], [c].[Email], [m].[Name] AS [MembershipType], [m].[DiscountPercent]
    FROM [rental].[Customers] AS [c]
    INNER JOIN [rental].[MembershipTypes] AS [m] ON [c].[MembershipTypeId] = [m].[Id]
    ORDER BY [c].[Name]
*/