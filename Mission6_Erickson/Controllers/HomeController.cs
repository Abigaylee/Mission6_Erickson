using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission6_Erickson.Models;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;

namespace Mission6_Erickson.Controllers
{
    public class HomeController : Controller
    {
        private MovieFormContext _context;

        public HomeController(MovieFormContext temp)
        {
            _context = temp;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetToKnow()
        {
            return View();
        }
        [HttpGet]
        public IActionResult MovieForm()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }


        [HttpPost]
        public IActionResult MovieForm(Movie response)
        {
            if (!ModelState.IsValid)
            {
                return View(response);
            }

            _context.Movies.Add(response);
            _context.SaveChanges();

            return View("Confirmation", response);
        }
        public IActionResult MovieList()
        {
            var movies = _context.Movies
                .Include(m => m.Category)
                .ToList();

            return View(movies);
        }
        public IActionResult Categories()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }
         [HttpGet]
        public IActionResult Edit(int id) 
        { 
            var recordToEdit = _context.Movies
                .Single(x => x.MovieId == id); 
            ViewBag.Categories = _context.Categories.ToList(); 
            return View("MovieForm", recordToEdit); 
        }

        [HttpPost]
        public IActionResult Edit(Movie UpdatedInfo)
        {
            _context.Update(UpdatedInfo);
            _context.SaveChanges();

            return RedirectToAction("MovieList");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var recordToDelete = _context.Movies
                .Single(x => x.MovieId == id);

            return View(recordToDelete);
     
        }

        [HttpPost]
        public IActionResult Delete(Movie UpdatedInfo)
        {
            _context.Movies.Remove(UpdatedInfo);
            _context.SaveChanges();

            return RedirectToAction("MovieList");
        }



    }
}