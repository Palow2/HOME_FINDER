using HOME_FINDER.Data;
using HOME_FINDER.Models;
using Microsoft.AspNetCore.Mvc;

namespace HOME_FINDER.Controllers
{
    public class MainController : Controller
    {
        private readonly ApplicationDbContext _context;
        public MainController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult HomePage()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }


        [HttpGet]
        public IActionResult addMessages()
        {
            return View();
        }

        [HttpPost]
        public IActionResult addMessages(Messages m)
        {
            if (ModelState.IsValid)
            {
                _context.Messages.Add(m);
                _context.SaveChanges();
                return RedirectToAction("HomePage");
            }
            return View(m);
        }
    }
}
