namespace codArd.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string questName { get; set; }
        public string QuestDescription { get; set; }
        public int testId { get; set; }
        public Test test { get; set; }

    }
}
