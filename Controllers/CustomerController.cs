using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers
{
    [Route("Customer")]
    public class CustomerController : Controller
    {
        [HttpGet("CustomerDetails/{id:int}")]
        public IActionResult CustomerDetails(int id){
            List<Customer> Customers = new List<Customer>(){
                new Customer { Id=1 ,Name = "Amin" },
                new Customer { Id=2 ,Name = "Aminc" },
                new Customer { Id=3 ,Name = "AMinecc" },
            };
            foreach(var c in Customers) {
                if (c.Id == id) {
                    return Content(c.Name);
                }
            }
            return Content("Not there");
        }
    }
}