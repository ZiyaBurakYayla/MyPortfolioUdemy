using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;

namespace MyPortfolioUdemy.Controllers
{
    public class StatisticController : Controller
    {
        MyPortfolioContext _context = new MyPortfolioContext();
        public IActionResult Index()
        {
            ViewBag.SkillsCount = _context.Skills.Count();
            ViewBag.ExperiencesCount = _context.Experiences.Count();
            ViewBag.TotalMessagesCount = _context.Messages.Count();
            ViewBag.SeenMessagesCount = _context.Messages.Where(m => m.IsRead).Count();
            ViewBag.UnseenMessagesCount = _context.Messages.Where(m => !m.IsRead).Count();
            return View();
        }
    }
}
