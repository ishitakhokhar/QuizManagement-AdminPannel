namespace QuizProject.Models
{
    public class QuizModel
    {
        public int? QuizID { get; set; }
        public string QuizName { get; set; }
        public string TotalQuestions { get; set; }
        public DateTime QuizDate { get; set; }=DateTime.Now;
        public int UserName { get; set; }
        public int Created { get; set; }
        public int Modified { get; set; }
    }
    public class QuizDropDownModel
    {
        public int QuizID { get; set; }
        public string QuizName { get; set; }
    }
}
