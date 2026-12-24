using codArd.Models;
using codArd.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace codArd.Controllers
{
    
   
    public class OfficeStudentController : Controller
    {
        public ApplicationDbContext _context; private readonly UserManager<ApplicationUser> _userManager;

        public OfficeStudentController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
            _context = context;
        }
        // GET: officeStudent
        public async Task<IActionResult> OfficeStudent()
        {
            var user = await _userManager.GetUserAsync(User);
            var Elements = _context.TopicToStudents.Include(x => x.topic).ThenInclude(x=> x.Tasks).Where(x => x.HaveAccess == true&&x.ApplicationUserId==user.Id).ToList();
            var model = new OfficeStudentViewModel { ts = Elements };
            
            return View(model);
        }

        // GET: officeStudent/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: officeStudent/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: officeStudent/Create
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

        // GET: officeStudent/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: officeStudent/Edit/5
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

        // GET: officeStudent/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: officeStudent/Delete/5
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
        public async Task<IActionResult> Task(int Id)
        {
            var tasks = new TaskViewModel(
                )
            {
                tasksViewModel = await _context.Tasks.Where(x =>  x.topicId == Id).ToListAsync(),
                theories = await _context.Theories.Where(x => x.topicId == Id).ToListAsync()
            };
            return View("TaskPerTopic",tasks);
        }
    }
}
