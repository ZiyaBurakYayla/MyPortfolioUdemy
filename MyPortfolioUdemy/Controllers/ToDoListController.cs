using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;
using MyPortfolioUdemy.DAL.Entitites;

namespace MyPortfolioUdemy.Controllers
{
    public class ToDoListController : Controller
    {
        MyPortfolioContext _context = new MyPortfolioContext();
        public IActionResult Index()
        {
            var values = _context.toDoLists.ToList();
            return View(values);
        }
        [HttpGet]
        public IActionResult AddToDoList()
        {
            return View();  
        }
        [HttpPost]
        public IActionResult AddToDoList(ToDoList toDoList)
        {
            toDoList.Status = false;
            _context.toDoLists.Add(toDoList);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteToDoList (int id)
        {
            var value = _context.toDoLists.Find(id);
            _context.toDoLists.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateToDoList(int id )
        {
            var value = _context.toDoLists.Find(id);
            return View(value); 
        }
        [HttpPost]
        public IActionResult UpdateToDoList (ToDoList toDoList)
        {
            _context.toDoLists.Update(toDoList);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult TChangeIsRead(int id)
        {
            var value = _context.toDoLists.Find(id);
            if (value.Status == true)
            {
                value.Status = false;
            }
            else
            {
                value.Status = true;
            }
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult ToDoListDetails(int id)
        {
            var value = _context.toDoLists.Find(id);
            return View(value);
        }
    }
}
