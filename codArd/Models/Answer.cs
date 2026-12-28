namespace codArd.Models
{
    public class Answer
    {
        public int Id { get; set;}
        public string answerName { get; set; }
        public string answerDescription { get; set; }
        public int questionId { get; set; }
        public Question question { get; set; }
    }
}
