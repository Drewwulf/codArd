
using codArd.Models;
using codArd.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Reflection.Metadata.Ecma335;

namespace codArd.Controllers
{
    public class TestController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TestController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult AddTest()
        {
            var Topics = _context.Topics
                .Where(OneTopic => OneTopic.IsDeleted == false)
                .ToList();

            var model = new TestViewModel1()
            {
                topics = Topics,
                tests = _context.Tests.Where(OneTest =>OneTest.isDeleted == false).ToList()
            };

            return View(model);
        }
        public IActionResult ReturnTest(string TestName, string TestDescription, int TopicId)
        {

            var Test = new Test()
            {
                testName = TestName,
                testDescription = TestDescription,
                TopicId = TopicId

            };
            _context.Tests.Add(Test);
            
            _context.SaveChanges();
            return RedirectToAction("AddTest");
        }

        public IActionResult ChangeTest(int Id)
        {

            var FindId = _context.Tests.Find(Id);

            var model = new TestViewModel1()
            {
                oneTest = FindId,
                topics = _context.Topics.Where(oneTest => oneTest.IsDeleted == false).ToList()
            };


            return View("EditForTest", model);
        }

        public IActionResult DeleteTest(int id)
        {
            var FindId = _context.Tests.Find(id);
            FindId.isDeleted = true;
            _context.SaveChanges();
            var FindOtherId = _context.Topics.Where(x => x.IsDeleted == false && x.Id == FindId.TopicId).Include(x => x.theories).FirstOrDefault();
            return View("AddTest", FindOtherId);
        }
        public IActionResult Change(TestViewModel1 model)
        {
            var FindId = _context.Tests.Find(model.oneTest.Id);
            FindId.testName = model.oneTest.testName;
            FindId.testDescription = model.oneTest.testDescription;
            FindId.TopicId = model.oneTest.TopicId;
            _context.SaveChanges();
            return View();
        }

        public IActionResult Quest()
        {
            return View();
        }
    }
}

