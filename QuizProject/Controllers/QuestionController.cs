using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Data;
using QuizProject.Models;

namespace QuizProject.Controllers
{
    [CheckAccess]
    public class QuestionController : Controller
    {
        private readonly IConfiguration configuration;

        public QuestionController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public IActionResult QuestionList(int? QuestionLevelID, string? Question, int? MinMarks, int? MaxMarks)
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                SqlCommand command;

                // Check if any filter is applied
                bool isSearch = QuestionLevelID.HasValue || !string.IsNullOrEmpty(Question) || MinMarks.HasValue || MaxMarks.HasValue;

                if (isSearch)
                {
                    command = new SqlCommand("PR_Question_Search", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserID", CommonVariable.UserID());
                    command.Parameters.AddWithValue("@QuestionLevelID", (object?)QuestionLevelID ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Question", (object?)Question ?? DBNull.Value);
                    command.Parameters.AddWithValue("@MinMarks", (object?)MinMarks ?? DBNull.Value);
                    command.Parameters.AddWithValue("@MaxMarks", (object?)MaxMarks ?? DBNull.Value);
                }
                else
                {
                    command = new SqlCommand("PR_Question_SelectAll", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserID", CommonVariable.UserID());
                }

                SqlDataReader reader = command.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

              
                ViewBag.QuestionLevelList = new List<QuestionLevelDropDownModel>
        {
            new QuestionLevelDropDownModel { QuestionLevelID = 1, QuestionLevel = "Easy" },
            new QuestionLevelDropDownModel { QuestionLevelID = 2, QuestionLevel = "Medium" },
            new QuestionLevelDropDownModel { QuestionLevelID = 3, QuestionLevel = "Hard" }
        };

                return View(dt);
            }
        }

        public IActionResult QuestionAddEdit(int QuestionID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                QuestionLevelDropDown();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("PR_Question_SelectByPK", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@QuestionID", QuestionID);
                        SqlDataReader reader = command.ExecuteReader();
                        DataTable table = new DataTable();
                        table.Load(reader);
                        QuestionModel questionModel = new QuestionModel();

                        if (table.Rows.Count > 0)
                        {
                            DataRow dataRow = table.Rows[0];
                            questionModel.QuestionID = Convert.ToInt32(dataRow["QuestionID"]);
                            questionModel.QuestionText = dataRow["QuestionText"].ToString();
                            questionModel.QuestionLevelID = Convert.ToInt32(dataRow["QuestionLevelID"]);
                            questionModel.OptionA = dataRow["OptionA"].ToString();
                            questionModel.OptionB = dataRow["OptionB"].ToString();
                            questionModel.OptionC = dataRow["OptionC"].ToString();
                            questionModel.OptionD = dataRow["OptionD"].ToString();
                            questionModel.CorrectOption = dataRow["CorrectOption"].ToString();
                            questionModel.QuestionMarks = Convert.ToInt32(dataRow["QuestionMarks"]);
                        }

                        return View("QuestionAddEdit", questionModel);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while fetching question details: " + ex.Message;
                return RedirectToAction("QuestionList");
            }
        }

        public IActionResult QuestionSave(QuestionModel questionModel)
        {
            if (!ModelState.IsValid)
            {
                QuestionLevelDropDown();
                return View("QuestionAddEdit", questionModel);
            }

            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(questionModel.QuestionID == null ? "PR_Question_Insert" : "PR_Question_Update", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        if (questionModel.QuestionID != null)
                        {
                            command.Parameters.Add("@QuestionID", SqlDbType.Int).Value = questionModel.QuestionID;
                        }
                        command.Parameters.Add("@QuestionText", SqlDbType.VarChar).Value = questionModel.QuestionText;
                        command.Parameters.Add("@OptionA", SqlDbType.VarChar).Value = questionModel.OptionA;
                        command.Parameters.Add("@OptionB", SqlDbType.VarChar).Value = questionModel.OptionB;
                        command.Parameters.Add("@OptionC", SqlDbType.VarChar).Value = questionModel.OptionC;
                        command.Parameters.Add("@OptionD", SqlDbType.VarChar).Value = questionModel.OptionD;
                        command.Parameters.Add("@CorrectOption", SqlDbType.VarChar).Value = questionModel.CorrectOption;
                        command.Parameters.Add("@QuestionMarks", SqlDbType.Int).Value = questionModel.QuestionMarks;
                        command.Parameters.Add("@QuestionLevelID", SqlDbType.Int).Value = questionModel.QuestionLevelID;
                        command.Parameters.AddWithValue("@UserID", CommonVariable.UserID());
                        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = true;
                        command.Parameters.Add("@Modified", SqlDbType.DateTime).Value = DateTime.Now;
                        command.Parameters.Add("@Created", SqlDbType.DateTime).Value = DateTime.Now;

                        command.ExecuteNonQuery();

                    }
                }
                TempData["SuccessMessage"] = "Question saved successfully.";
                return RedirectToAction("QuestionList");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while saving the question: " + ex.Message;
                QuestionLevelDropDown();

                return View("QuestionAddEdit", questionModel);
            }
        }

        public IActionResult QuestionDelete(int QuestionID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("PR_Question_DeleteByPK", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@QuestionID", SqlDbType.Int).Value = QuestionID;
                        command.ExecuteNonQuery();
                    }
                }
                TempData["SuccessMessage"] = "Question deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the question: " + ex.Message;
            }
            return RedirectToAction("QuestionList");
        }

        public void QuestionLevelDropDown()
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("PR_QuestionLevel_DropDown", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@UserID", CommonVariable.UserID());
                        SqlDataReader reader = command.ExecuteReader();
                        DataTable table = new DataTable();
                        table.Load(reader);
                        ViewBag.QuestionLevelList = table.AsEnumerable().Select(data => new QuestionLevelDropDownModel
                        {
                            QuestionLevelID = Convert.ToInt32(data["QuestionLevelID"]),
                            QuestionLevel = data["QuestionLevel"].ToString()
                        }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while loading question levels: " + ex.Message;
            }
        }
    }
}
