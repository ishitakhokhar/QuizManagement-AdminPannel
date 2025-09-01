using QuizProject.Controllers;
using System.Data;

namespace QuizProject.Models
{
    public class QuizSearchViewModel
    {
        public string? QuizName { get; set; }
        public int? MinQuestion { get; set; }
        public int? MaxQuestion { get; set; }
        public DateTime? FromQuizDate { get; set; }
        public DateTime? ToQuizDate { get; set; }

        public DataTable? ResultTable { get; set; }
    }

}
