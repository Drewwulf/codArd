using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codArd.Controllers
{
    [Authorize(Roles = "Teacher, Admin")]
    public class TasksToStudentsController:Controller
    {

        private ApplicationDbContext _context;
        public TasksToStudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult TasksToStudent()
        {
            var tasks = _context.Tasks.Where(t=>t.IsDeleted == false).ToList();
            var students = _context.Users.ToList();
            return View();


        }
    }
}
