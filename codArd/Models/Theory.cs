using Microsoft.AspNetCore.Components.Web;

namespace codArd.Models
{
    public class Theory
    {
            public int Id { get; set; }
            public string Heading { get; set; }
            public string ContentOne { get; set; }
            public int topicId { get; set; }
        public bool isDeleted { get; set; }
        public Topic Topic { get; set; }
    }
}
