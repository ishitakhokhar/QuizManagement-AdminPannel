using System;
using System.Collections.Generic;

namespace QuizProject.Models
{
    public class DashboardViewModel
    {
        public int TotalQuizzes { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalUsers { get; set; }
        public int TotalQuestionLevels { get; set; }

        public List<QuizModel> RecentQuizzes { get; set; }
        public List<QuestionModel> RecentQuestions { get; set; }
    }
}
