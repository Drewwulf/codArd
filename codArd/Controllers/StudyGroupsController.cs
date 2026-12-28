using codArd.Models;
using codArd.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace codArd.Controllers
{
    public class StudyGroupsController : Controller
    {
        private ApplicationDbContext _context;
        public StudyGroupsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "Teacher, Admin")]
        public IActionResult StudyGroup()
        {

            var groups = _context.StudyGroups.ToList();
            var model2 = new StudyGroupViewModel
            {
                StudyGroups = _context.StudyGroups.ToList()
            };

            return View(model2);
        }
        public IActionResult AddStudyGroup(StudyGroupViewModel model)
        {
            
            var group = new StudyGroup()
            {
                Name = model.Name,
                GroupDescription = model.GroupDesc,
                IsIndividual = model.IsIndividual


            };
            _context.StudyGroups.Add(group);
            _context.SaveChanges();

            return View();
        }
    
            }
}
