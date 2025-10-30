using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;

namespace MyPortfolioUdemy.ViewComponents
{
    public class _AboutComponentPartial : ViewComponent
    {
        MyPortfolioContext _context = new MyPortfolioContext();
        public IViewComponentResult Invoke()
        {
            ViewBag.aboutTitle = _context.Abouts.Select(m => m.Title).FirstOrDefault();
            ViewBag.aboutSubDescription = _context.Abouts.Select(m => m.SubDescription).FirstOrDefault();
            ViewBag.aboutDetails = _context.Abouts.Select(m => m.Details).FirstOrDefault();
            return View();
        }   
    }
}
