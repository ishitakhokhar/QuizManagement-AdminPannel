namespace QuizProject.Models
{
    public class QuizWiseQuestionModel
    {
        public int? QuizWiseQuestionID { get; set; }
        public int QuizID { get; set; }
        public int QuestionID { get; set; }
        public int UserID { get; set; }
        public DateTime Created { get; set; } = DateTime.Now;
        public DateTime Modified { get; set; } = DateTime.Now;
    }
}
