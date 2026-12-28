using Microsoft.AspNetCore.Mvc;

namespace MovieInfoPortal.Controllers
{
    public class MovieController : Controller
    {
        // Action 1: Index - uses ViewData to pass movie details
        public IActionResult Index()
        {
            ViewData["Title"] = "Movie Information";
            ViewData["MovieName"] = "Interstellar";
            ViewData["Director"] = "Christopher Nolan";
            ViewData["Genre"] = "Science Fiction";
            ViewData["Duration"] = "169 minutes";
            ViewData["ReleaseYear"] = 2014;

            return View();
        }

        // Action 2: Recommendations - uses ViewBag to pass a list of five movie names
        public IActionResult Recommendations()
        {
            ViewData["Title"] = "Movie Recommendations";
            // Stored in ViewData and retrieved in the view via ViewBag
            ViewData["BasedOnMovie"] = "Interstellar";

            ViewBag.RecommendedMovies = new List<string>
            {
                "Inception",
                "The Martian",
                "Arrival",
                "Gravity",
                "Blade Runner 2049"
            };

            return View();
        }
    }
}
