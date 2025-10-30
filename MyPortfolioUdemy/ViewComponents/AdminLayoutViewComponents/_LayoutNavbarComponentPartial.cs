using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;

namespace MyPortfolioUdemy.ViewComponents.AdminLayoutViewComponents
{
    public class _LayoutNavbarComponentPartial : ViewComponent
    {
        MyPortfolioContext _context = new MyPortfolioContext();
        public IViewComponentResult Invoke()
        {
            ViewBag.ToDoListCount = _context.toDoLists.Where(m => m.Status == false).Count();
            var values = _context.toDoLists.Where(m => m.Status == false).ToList();
            return View(values);  
        }
    }
}
