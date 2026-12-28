using codArd.Migrations;
using System;
using System.Collections.Generic;
using System.Text;

namespace codArd.Models.ViewModels
{
    public class StudyGroupViewModel
    {
       public bool IsIndividual{ get; set; }
       public string Name { get; set; }
       public string GroupDesc { get; set; }
        public List<StudyGroup> StudyGroups { get; set; }

        
    }
}
