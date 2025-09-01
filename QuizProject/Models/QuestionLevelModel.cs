using System.ComponentModel.DataAnnotations;

namespace QuizProject.Models
{
    public class QuestionLevelModel
    {
        public int? QuestionLevelID { get; set; }
        public string QuestionLevel { get; set; }
        public int UserID { get; set; }
        public DateTime Created { get; set; } = DateTime.Now;
        public DateTime Modified { get; set; }
    }


    public class QuestionLevelDropDownModel
    {
        public int QuestionLevelID { get; set; }
        public string QuestionLevel { get; set; }
    }
}
