
using codArd.Models;
using codArd.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace codArd.Controllers
{
    [Authorize(Roles = "Teacher, Admin")]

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

     
        public IActionResult Add(TopicToStudentViewModel ApplicationUser)
        {
            TopicToStudent topicToStudent = new TopicToStudent()
            {
                ApplicationUserId = ApplicationUser.userId, // рядок (string), наприклад, з UserManager.GetUserId(User)
                TopicId = ApplicationUser.topicId,          // число (int), ID існуючої теми з таблиці Topics
                HaveAccess = true           // булеве значення (bool)
            };
            _context.TopicToStudents.Add(topicToStudent);
            _context.SaveChanges();
            return RedirectToAction("testing");
        }
    }

}
