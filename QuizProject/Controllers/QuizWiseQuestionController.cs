using Microsoft.AspNetCore.Mvc;
using QuizProject.Models;
using System.Data;
using System.Data.SqlClient;

namespace QuizProject.Controllers
{
    public class QuizWiseQuestionController : Controller
    {
        private IConfiguration configuration;

        public QuizWiseQuestionController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }
        #region AddView
        public IActionResult AddQuizWiseQuestion(int? QuizWiseQuestionID)
        {
            int? userId = CommonVariable.UserID();
            if (userId == null)
            {
                TempData["ErrorMessage"] = "User session expired. Please log in again.";
                return RedirectToAction("Login", "User");
            }

            if (QuizWiseQuestionID == null)
            {
                QuizDropDown();
                QuestionDropDown();
                UserDropDown();
                return View("QuizWiseQuestionAddEdit", new QuizWiseQuestionModel());
            }


            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_QuizWiseQuestion_SelectByPK";
            command.Parameters.AddWithValue("@QuizWiseQuestionID", QuizWiseQuestionID);
            command.Parameters.AddWithValue("@UserID", userId); 

            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            QuizWiseQuestionModel model = new QuizWiseQuestionModel();

            foreach (DataRow dataRow in table.Rows)
            {
                model.QuizWiseQuestionID = Convert.ToInt32(dataRow["QuizWiseQuestionsID"]);
                model.QuizID = Convert.ToInt32(dataRow["QuizID"]);
                model.QuestionID = Convert.ToInt32(dataRow["QuestionID"]);
                model.UserID = Convert.ToInt32(dataRow["UserID"]);
            }

            QuizDropDown();
            QuestionDropDown();
            UserDropDown();

            return View("QuizWiseQuestionAddEdit", model); 
        }

        #endregion
        #region SelectAll
        public IActionResult QuizWiseQuestionList()
        {
            int? userId = CommonVariable.UserID();
            if (userId == null)
            {
                TempData["ErrorMessage"] = "User session expired. Please log in again.";
                return RedirectToAction("Login", "User");
            }
            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_QuizWiseQuestion_SelectAll";
            command.Parameters.AddWithValue("@UserID", userId);
            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            return View(table);
        }
        #endregion
        #region Delete
        public IActionResult QuizWiseQuestionDelete(int QuizWiseQuestionID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_QuizWiseQuestions_DeleteByPK";
                    command.Parameters.Add("@QuizWiseQuestionID", SqlDbType.Int).Value = QuizWiseQuestionID;


                    command.ExecuteNonQuery();
                }

                TempData["SuccessMessage"] = "Quiz deleted successfully.";
                return RedirectToAction("QuizWiseQuestionList");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the Quiz: " + ex.Message;
                return RedirectToAction("QuizWiseQuestionList");
            }
        }
        #endregion
        #region User_DropDown
        public void UserDropDown()
        {
            string? userIdStr = HttpContext.Session.GetString("UserID");

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                TempData["ErrorMessage"] = "User session expired. Please log in again.";
                ViewBag.UserList = new List<UserDropDownModel>(); // Send empty list to avoid further errors
                return;
            }

            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command2 = connection.CreateCommand();
            command2.CommandType = CommandType.StoredProcedure;
            command2.CommandText = "PR_User_SelectForDropDown";
            command2.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;

            SqlDataReader reader2 = command2.ExecuteReader();
            DataTable dataTable2 = new DataTable();
            dataTable2.Load(reader2);

            List<UserDropDownModel> UserList = new List<UserDropDownModel>();
            foreach (DataRow data in dataTable2.Rows)
            {
                UserDropDownModel model = new UserDropDownModel();
                model.UserID = Convert.ToInt32(data["UserID"]);
                model.UserName = data["UserName"].ToString();
                UserList.Add(model);
            }

            ViewBag.UserList = UserList;
        }
        #endregion
        #region Question_DropDown
        public void QuestionDropDown()
        {
            // Safely get UserID from session
            string? userIdStr = HttpContext.Session.GetString("UserID");

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                ViewBag.QuestionList = new List<QuestionDropDownModel>(); // Empty fallback
                //TempData["ErrorMessage"] = "User session expired. Please log in again.";
                return;
            }

            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command2 = connection.CreateCommand();
            command2.CommandType = CommandType.StoredProcedure;
            command2.CommandText = "PR_Question_SelectForDropDown";
            command2.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;

            SqlDataReader reader2 = command2.ExecuteReader();
            DataTable dataTable2 = new DataTable();
            dataTable2.Load(reader2);

            List<QuestionDropDownModel> QuestionList = new List<QuestionDropDownModel>();
            foreach (DataRow data in dataTable2.Rows)
            {
                QuestionDropDownModel model = new QuestionDropDownModel();
                model.QuestionID = Convert.ToInt32(data["QuestionID"]);
                model.QuestionText = data["QuestionText"].ToString();
                QuestionList.Add(model);
            }

            ViewBag.QuestionList = QuestionList;
        }

        #endregion
        #region Quiz_DropDown
        public void QuizDropDown()
        {
            // Check session first
            string? userIdStr = HttpContext.Session.GetString("UserID");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                ViewBag.QuizList = new List<QuizDropDownModel>(); 
                //TempData["ErrorMessage"] = "User session expired. Please log in again.";
                return;
            }

            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command2 = connection.CreateCommand();
            command2.CommandType = System.Data.CommandType.StoredProcedure;
            command2.CommandText = "PR_Quiz_SelectForDropDown";
            command2.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;

            SqlDataReader reader2 = command2.ExecuteReader();
            DataTable dataTable2 = new DataTable();
            dataTable2.Load(reader2);

            List<QuizDropDownModel> QuizList = new List<QuizDropDownModel>();
            foreach (DataRow data in dataTable2.Rows)
            {
                QuizDropDownModel model = new QuizDropDownModel();
                model.QuizID = Convert.ToInt32(data["QuizID"]);
                model.QuizName = data["QuizName"].ToString();
                QuizList.Add(model);
            }
            ViewBag.QuizList = QuizList;
        }
        #endregion
        #region QuizWiseQuestion_AddEdit
        // GET: Show Add/Edit form
        public IActionResult QuizWiseQuestionAddEdit(int? id)
        {
            // Load dropdowns
            QuizDropDown();
            QuestionDropDown();
            UserDropDown();

            QuizWiseQuestionModel model = new QuizWiseQuestionModel();

            if (id != null)
            {
                // Load existing record to edit
                string connectionString = this.configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand("PR_QuizWiseQuestion_SelectByPK", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@QuizWiseQuestionID", id);
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        model.QuizWiseQuestionID = Convert.ToInt32(reader["QuizWiseQuestionID"]);
                        model.QuizID = Convert.ToInt32(reader["QuizID"]);
                        model.QuestionID = Convert.ToInt32(reader["QuestionID"]);
                        model.UserID = Convert.ToInt32(reader["UserID"]);
                        model.Created = Convert.ToDateTime(reader["Created"]);
                        model.Modified = Convert.ToDateTime(reader["Modified"]);
                    }
                }
            }

            return View(model); 
        }
        #endregion
        [HttpPost]
        public IActionResult QuizWiseQuestionAddEdit(QuizWiseQuestionModel model)
        {
            if (ModelState.IsValid)
            {
                string UserIdString = HttpContext.Session.GetString("UserID");
                if (string.IsNullOrEmpty(UserIdString) || !int.TryParse(UserIdString, out int UserID))
                {
                    return RedirectToAction("Login", "User");
                }

                using SqlConnection connection = new(configuration.GetConnectionString("ConnectionString"));
                connection.Open();
                using SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;

                if (model.QuizWiseQuestionID == null)
                {
                    command.CommandText = "PR_QuizWiseQuestion_Insert";
                    TempData["SuccessMessage"] = "QuizWiseQuestion added successfully.";
                }
                else
                {
                    command.CommandText = "PR_QuizWiseQuestions_Update";
                    command.Parameters.Add("@QuizWiseQuestionID", SqlDbType.Int).Value = model.QuizWiseQuestionID;
                    TempData["SuccessMessage"] = "QuizWiseQuestion updated successfully.";
                }

                command.Parameters.Add("@QuizID", SqlDbType.Int).Value = model.QuizID;
                command.Parameters.Add("@QuestionID", SqlDbType.Int).Value = model.QuestionID;
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                command.Parameters.Add("@Created", SqlDbType.DateTime).Value = model.Created;
                command.Parameters.Add("@Modified", SqlDbType.DateTime).Value = model.Modified;

                command.ExecuteNonQuery();
            }

            QuizDropDown();
            QuestionDropDown();
            UserDropDown();
            return View(model);
        }


    }
}
