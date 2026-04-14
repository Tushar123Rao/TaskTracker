using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using TaskTracker.Data;
using TaskTracker.Models;
using TaskTracker.ViewModels;
namespace TaskTracker.Controllers
{
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(string searchText, int? categoryId, bool? status, string sortBy)
        {
            ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name");
            var tasks = _context.TaskItems.Include(t => t.Category).AsQueryable();
            if (!string.IsNullOrEmpty(searchText))
            {
                tasks = tasks.Where(x => x.Title.Contains(searchText));
            }
            if(categoryId != null)
            {
                tasks = tasks.Where(x => x.CategoryId == categoryId);
            }
            if (status.HasValue)
            {
                tasks = tasks.Where(x => x.IsCompleted == status);
            }
            switch (sortBy)
            {
                case "Id":
                    tasks = tasks.OrderBy(x => x.Id);
                    break;

                case "Title":
                    tasks = tasks.OrderBy(x => x.Title);
                    break;

                case "DueDate":
                    tasks.OrderBy(x => x.DueDate);
                    break;
            }
            return View(tasks.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.CategoryList = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name");
            return View();
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var deleteitem = _context.TaskItems.FirstOrDefault(t => t.Id == id);
            if(deleteitem == null)
            {
                return NotFound($"Item with ID: {id} Not Found");
            }
            return View(deleteitem);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var task1 = _context.TaskItems.Where(t => t.Id == id).Include(t => t.Category).FirstOrDefault();

            if(task1 == null)
            {
                return NotFound($"Task with ID: {id} Not Found");
            }
            return View(task1);
        }

        [HttpPost]
        public IActionResult Create(TaskItem item)
        {
            _context.TaskItems.Add(item);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var deleteitems = _context.TaskItems.FirstOrDefault(t => t.Id == id);
            if(deleteitems == null)
            {
                return NotFound($"Item with ID: {id} Not Found");
            }
            _context.TaskItems.Remove(deleteitems);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var updateitem = _context.TaskItems.FirstOrDefault(t => t.Id == id);
            if(updateitem == null)
            {
                return NotFound($"Task with ID: {id} Not Found");
            }
            return View(updateitem);
        }

        [HttpPost]
        public IActionResult Edit(TaskItem item)
        {
            if (!ModelState.IsValid)
            {
                return View(item);
            }

            var updateitem = _context.TaskItems.FirstOrDefault(t => t.Id == item.Id);
            if(updateitem == null)
            {
                return NotFound($"Task with ID: {item.Id} Not Found");
            }
            updateitem.Title = item.Title;
            updateitem.Description = item.Description;
            updateitem.DueDate = item.DueDate;
            updateitem.IsCompleted = item.IsCompleted;
            updateitem.Priority = item.Priority; 

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
