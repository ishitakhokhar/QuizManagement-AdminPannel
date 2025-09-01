using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using QuizProject.Models;

namespace QuizProject.Controllers
{
    [CheckAccess]
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            DataSet ds = new DataSet();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("usp_GetDashboardData", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", CommonVariable.UserID()); // Replace with dynamic UserId if needed

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                }
            }

            var dashboardData = new DashboardViewModel();

            if (ds.Tables.Count > 0)
            {
                // Step 1: Assign Counts
                DataRow row = ds.Tables[0].Rows[0];
                dashboardData.TotalQuizzes = Convert.ToInt32(row["TotalQuizzes"]);
                dashboardData.TotalQuestions = Convert.ToInt32(row["TotalQuestions"]);
                dashboardData.TotalUsers = Convert.ToInt32(row["TotalUsers"]);
                dashboardData.TotalQuestionLevels = Convert.ToInt32(row["TotalQuestionLevels"]);

                // Step 2: Assign Recent Quizzes
                dashboardData.RecentQuizzes = new List<QuizModel>();
                foreach (DataRow quizRow in ds.Tables[1].Rows)
                {
                    dashboardData.RecentQuizzes.Add(new QuizModel
                    {
                        QuizID = Convert.ToInt32(quizRow["QuizID"]),
                        QuizName = quizRow["QuizName"].ToString(),
                        TotalQuestions = quizRow["TotalQuestions"].ToString(),
                        QuizDate = Convert.ToDateTime(quizRow["QuizDate"])
                    });
                }

                // Step 3: Assign Recent Questions
                dashboardData.RecentQuestions = new List<QuestionModel>();
                foreach (DataRow questionRow in ds.Tables[2].Rows)
                {
                    dashboardData.RecentQuestions.Add(new QuestionModel
                    {
                        QuestionID = Convert.ToInt32(questionRow["QuestionID"]),
                        QuestionText = questionRow["QuestionText"].ToString(),
                        QuestionMarks = Convert.ToInt32(questionRow["QuestionMarks"]),
                        CorrectOption = questionRow["CorrectOption"].ToString()
                    });
                }
            }

            return View(dashboardData);
        }
    }
}
