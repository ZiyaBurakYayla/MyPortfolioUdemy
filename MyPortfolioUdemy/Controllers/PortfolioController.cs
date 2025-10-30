using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;
using MyPortfolioUdemy.DAL.Entitites;

namespace MyPortfolioUdemy.Controllers
{
    public class PortfolioController : Controller
    {
        MyPortfolioContext _context = new MyPortfolioContext();
        public IActionResult Index()
        {
            int adet = _context.Portfolios.Count();
            double yuzde = adet * 12;
            if (adet == 8)
            {
                yuzde = 100;
            }
            if (yuzde > 100)
            {
                yuzde = 100;
            }
            ViewBag.dgr = yuzde;
            var values = _context.Portfolios.ToList();
            return View(values);
        }
        [HttpGet]
        public IActionResult AddPortfolio()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddPortfolio(Portfolio portfolio)
        {
            _context.Portfolios.Add(portfolio);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult DeletePortfolio(int id)
        {
            var values = _context.Portfolios.Find(id);
            _context.Portfolios.Remove(values);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdatePortfolio(int id)
        {
            var values = _context.Portfolios.Find(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult UpdatePortfolio(Portfolio p)
        {
            _context.Portfolios.Update(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
