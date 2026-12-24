namespace codArd.Models
{
    public class TaskToStudent
    {
        public int Id { get; set; }

        public string ApplicationUserId { get; set; }

        public int TaskId { get; set; }

        public bool IsCompleted { get; set; }

        public Task task { get; set; }

        public ApplicationUser user { get; set; }
    }
}