using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;

namespace MyPortfolioUdemy.Controllers
{
    public class MessageController : Controller
    {
        MyPortfolioContext _context = new MyPortfolioContext();
        public IActionResult Index()
        {
            var values = _context.Messages.ToList();
            return View(values);
        }

        public IActionResult ChangeIsRead(int id)
        {
            var value = _context.Messages.Find(id);
            if (value.IsRead == true)
            {
                value.IsRead = false;
            }
            else
            {
                value.IsRead = true;
            }
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteMessage(int id)
        {
            var value = _context.Messages.Find(id);
            _context.Messages.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult MessageDetails(int id)
        {
            var value = _context.Messages.Find(id);
            return View(value);
        }
    }
}
