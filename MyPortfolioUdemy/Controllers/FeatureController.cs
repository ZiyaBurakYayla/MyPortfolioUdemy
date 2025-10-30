using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;
using MyPortfolioUdemy.DAL.Entitites;

namespace MyPortfolioUdemy.Controllers
{
    public class FeatureController : Controller
    {
        MyPortfolioContext _context = new MyPortfolioContext();

        [HttpGet]
        public IActionResult UpdateFeature()
        {
            int id = 1;
            var values = _context.Features.Find(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult UpdateFeature(Feature f)
        {
            _context.Features.Update(f);
            _context.SaveChanges();
            return RedirectToAction("UpdateFeature");
        }
    }
}
