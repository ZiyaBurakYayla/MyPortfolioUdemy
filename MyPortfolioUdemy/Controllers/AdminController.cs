using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;
using MyPortfolioUdemy.DAL.Entitites;

namespace MyPortfolioUdemy.Controllers
{
    public class AdminController : Controller
    {
        MyPortfolioContext _context = new MyPortfolioContext();
        public IActionResult Index()
        {  
            var values = _context.Admins.ToList();
            return View(values);
        }
        [HttpGet]
        public IActionResult AddAdmin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddAdmin(Admin admin)
        {
            _context.Admins.Add(admin);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult DeleteAdmin(int id)
        {
            var values = _context.Admins.Find(id);
            _context.Admins.Remove(values);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateAdmin(int id)
        {
            var values = _context.Admins.Find(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult UpdateAdmin(Admin p)
        {
            _context.Admins.Update(p);
            _context.SaveChanges();
            int id = Convert.ToInt32(HttpContext.Session.GetInt32("username"));
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult TUpdateAdmin()
        {
            int id = Convert.ToInt32(HttpContext.Session.GetInt32("username"));
            var values = _context.Admins.Find(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult TUpdateAdmin(Admin p)
        {
            _context.Admins.Update(p);
            _context.SaveChanges();
            int id = Convert.ToInt32(HttpContext.Session.GetInt32("username"));
            return RedirectToAction("AdminDetails");
        }

        public IActionResult AdminDetails()
        {
            int id = Convert.ToInt32(HttpContext.Session.GetInt32("username"));
            var values = _context.Admins.Find(id) ;
            return View(values);
        }
    }
}
