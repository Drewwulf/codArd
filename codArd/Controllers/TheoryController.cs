using codArd.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace codArd.Controllers
{      [Authorize(Roles = "Teacher, Admin")]
    public class TheoryController:Controller
    {
        private ApplicationDbContext _context;

        public TheoryController(ApplicationDbContext contex)
        {
            _context = contex;
        }
  

        public IActionResult Index(int Id)
        {
            var FindId = _context.Topics.Where(x=>x.IsDeleted ==false&&x.Id==Id).Include(x=>x.theories).FirstOrDefault();
            return View(FindId);
        }


        public IActionResult Text(string Heading, string ContentOne, int TopicsId)
        {
            var Theory = new Theory()
            {
                Heading = Heading,
                ContentOne = ContentOne,
                topicId = TopicsId
            };
            _context.Theories.Add(Theory);
            _context.SaveChanges();
            var FindId = _context.Topics.Where(x => x.IsDeleted == false && x.Id == TopicsId).Include(x => x.theories).FirstOrDefault();
            return View("Index", FindId);
        }
        public IActionResult ForDelet(int id)
        {
            var FindId = _context.Theories.Find(id);
            FindId.isDeleted = true;
            _context.SaveChanges();
            var FindOtherId = _context.Topics.Where(x => x.IsDeleted == false && x.Id == FindId.topicId).Include(x => x.theories).FirstOrDefault();
            return View("Index", FindOtherId);
        }

        public IActionResult Edits(int id)
        {
            var FindId = _context.Theories.Find(id);
            return View(FindId);
        }

        public IActionResult ElementsEdits(string name, string ContentOne, int id )
        {
            var FindId = _context.Theories.Find(id);
            FindId.Heading = name;
            FindId.ContentOne = ContentOne;
            _context.SaveChanges();
            return View("Edits", FindId);
        }
        
    }
}
