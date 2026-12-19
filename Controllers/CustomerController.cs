using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AspCoreFirstApp.Controllers
{
    [Route("Customer")]
    public class CustomerController : Controller
    {
        private readonly RentalDbContext _db;

        public CustomerController(RentalDbContext db) => _db = db;

        private async Task PopulateMembershipTypeAsync(int? selectedMembershipTypeId = null)
        {
            var MembershipTypes = await _db.MembershipTypes.AsNoTracking().ToListAsync();
            ViewBag.MembershipTypes = new SelectList(MembershipTypes, "Id", "Name", selectedMembershipTypeId);
        }        

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index(){
            return View(await _db.Customers
            .AsNoTracking()
            .Include(c => c.MembershipType)
            .OrderBy(c => c.Name)
            .ToListAsync()
            );
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create() {
            await PopulateMembershipTypeAsync();
            return(View());
        } 

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name" , "Email" , "MembershipTypeId")] Customer Customer)
        {

            if (!ModelState.IsValid) {
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                await PopulateMembershipTypeAsync(Customer.MembershipTypeId);
                return View(Customer);
            }
            _db.Customers.Add(Customer);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

//SQL OutPut Index
/*
    SELECT [c].[Id], [c].[Email], [c].[MembershipTypeId], [c].[Name], [m].[Id], [m].[DiscountPercent], [m].[Name]
    FROM [rental].[Customers] AS [c]
    INNER JOIN [rental].[MembershipTypes] AS [m] ON [c].[MembershipTypeId] = [m].[Id]
    ORDER BY [c].[Name]
*/