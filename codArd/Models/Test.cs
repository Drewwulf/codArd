namespace codArd.Models
{
    public class Test
    {
        public int Id { get; set; }
        public string testName { get; set; }
        public string testDescription { get; set; }
        public bool isDeleted { get; set; } = false;
        public int TopicId { get; set; }
        public Topic Topic { get; set; }
    }

}