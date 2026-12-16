using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers
{
    [Route("Movie")]
    public class MovieController : Controller
    {
        [HttpGet("")]
        [HttpGet("Index")]
        public IActionResult Index(){
            List<Movie> movies = new List<Movie>(){
                new Movie { Id=1 ,Name = "Movie 1" },
                new Movie { Id=2 ,Name = "Movie 2" },
                new Movie { Id=3 ,Name = "Movie 3" },
            };
            return View(movies);
        }

        [HttpGet("Edit/{id:int}")]
        public IActionResult Edit(int id) {
            return Content("Test ID" + id);
        }

        //Route definition
        [HttpGet("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")] //? means month is optional
        public IActionResult ByRelease(int month , int year) {
            return Content("month : " + month + " year : " + year);
        }

        [HttpGet("liste")]
        public IActionResult List(){
            List<Movie> movies = new List<Movie>(){
                new Movie { Id=1 ,Name = "Movie 1" },
                new Movie { Id=2 ,Name = "Movie 2" },
                new Movie { Id=3 ,Name = "Movie 3" },
            };
            return View(movies);
        }
        [HttpGet("liste/details/{id:int}")]
        public IActionResult Details(int id){
            List<Movie> movies = new List<Movie>(){
                new Movie { Id=1 ,Name = "Movie 1" },
                new Movie { Id=2 ,Name = "Movie 2" },
                new Movie { Id=3 ,Name = "Movie 3" },
            };
            foreach(var m in movies){
                if (m.Id == id){
                    return View(m);     
                }
            }
            return Content("404");
        }
    }
}