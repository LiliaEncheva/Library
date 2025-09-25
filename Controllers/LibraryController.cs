using Library.Data;
using Library.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Library.ViewModels;

namespace Library.Controllers
{
    public class LibraryController : Controller
    {
        private readonly ApplicationDbContext _context;
        public LibraryController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            IQueryable<Book> query = _context.Set<Book>();
            LibraryTableViewModel model = new LibraryTableViewModel();
            model.Data = query.ToList();
            return View(model);
        }
        public IActionResult Create()
        {
            LibraryViewModel model = new LibraryViewModel();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(LibraryViewModel viewModel)
        {
           Book entity = new Book();
            if (ModelState.IsValid)
            {
                try
                {
                    viewModel.MapTo(entity);
                    _context.Books.Add(entity);
                    _context.SaveChanges();
                    TempData["success"] = $"Картина \"{entity.Name}\" е добавена успешно!";
                }
                catch
                {
                    TempData["error"] = "Картината не може да бъде добавена!";
                }
            }
            return View(viewModel);
        }

        public IActionResult Update(int Id)
        {
            Book? entity = _context.Books.Find(Id);
            if (entity == null)
            {
                TempData["error"] = "картината не може да бъде намерена!";
                return RedirectToAction("Index");
            }
            LibraryViewModel viewModel = new LibraryViewModel();
            viewModel.MapFrom(entity);
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Update(LibraryViewModel viewModel)
        {
            Book entity = _context.Books.Find(viewModel.Id);
            if (ModelState.IsValid)
            {
                try
                {
                    viewModel.MapTo(entity);
                    _context.Books.Update(entity);
                    _context.SaveChanges();
                    TempData["success"] = $"Картина \"{entity.Name}\" е записана успешно!";
                }
                catch
                {
                    TempData["error"] = "Промените не бяха записани!";
                }
            }
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Delete(int Id)
        {
            Book? entity = _context.Books.Find(Id);
            if (entity == null)
            {
                TempData["error"] = "Такава картина не съществува!";
                return RedirectToAction("Index");
            }
            try
            {
                _context.Books.Remove(entity);
                _context.SaveChanges();
                TempData["success"] = $"Картина \"{entity.Name}\" е изтрита успешно!";
            }
            catch
            {
                TempData["error"] = $"Възникна грешка при изтриването!";
            }
            return RedirectToAction("Index");
        }
    }
}
