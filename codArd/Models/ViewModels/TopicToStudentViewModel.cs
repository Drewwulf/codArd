namespace codArd.Models.ViewModels
{
    public class TopicToStudentViewModel
    {
        public List<Topic> Topics { get; set; }
        public List<ApplicationUser> ApplicationUsers { get; set; }


        public int topicId { get; set; }
        public string userId { get; set; }
    }
}
