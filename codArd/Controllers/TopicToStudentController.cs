using codArd.Migrations;
using codArd.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace codArd.Controllers
{

    public class TopicToStudentController : Controller
    {
        private ApplicationDbContext _context;
        public TopicToStudentController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: TopicToStudentController
        public ActionResult testing()
        {
            var model = new TopicToStudentViewModel()
            {
                Topics = _context.Topics.ToList(),
                ApplicationUsers = _context.Users.ToList()

            };

            return View(model);
        }

        // GET: TopicToStudentController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: TopicToStudentController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TopicToStudentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TopicToStudentController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TopicToStudentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TopicToStudentController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TopicToStudentController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
