using System;
using System.Collections.Generic;
using System.Text;

namespace codArd.Models.ViewModels
{
    public class TestViewModel1
    {
        public List<Topic> topics { get; set; }
        public List<Test> tests{ get; set; }
        public Test oneTest { get; set; }
    }
    
}
