namespace codArd.Models
{
    public class TopicToStudent
    {
        public int Id { get; set; }
        public string ApplicationUserId { get; set; }
        public int TopicId { get; set; }
        public bool HaveAccess { get; set; }
        public Topic topic { get; set; }
        public ApplicationUser User { get; set; }

    }
}
