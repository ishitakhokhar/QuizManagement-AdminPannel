using Microsoft.AspNetCore.Mvc;
using QuizProject.Models;
using QuizProject.Models;
using System.Data;
using System.Data.SqlClient;

namespace QuizProject.Controllers
{
    public class QuestionLevelController : Controller
    {

        private IConfiguration configuration;

        public QuestionLevelController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public IActionResult Index()
        {
            return View();
        }
        #region AddQuestionLevel
        public ActionResult AddQuestionLevel(int? QuestionLevelID)
        {
            UserDropDown();
            if (QuestionLevelID == null)
                return View();

            string connectionString = configuration.GetConnectionString("ConnectionString");
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_QuestionLevel_SelectByPK";
            command.Parameters.AddWithValue("@QuestionLevelID", QuestionLevelID);

            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);

            if (table.Rows.Count == 0) return View();

            DataRow row = table.Rows[0];
            QuestionLevelModel model = new QuestionLevelModel
            {
                QuestionLevelID = QuestionLevelID,
                QuestionLevel = row["QuestionLevel"].ToString(),
                UserID = Convert.ToInt32(row["UserID"]),
                Created = Convert.ToDateTime(row["Created"]),
                Modified = Convert.ToDateTime(row["Modified"])
            };

            return View(model);
        }
        #endregion


        #region Select
        public IActionResult QuestionLevelList()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_QuestionLevel_SelectAll";

            int? userIdNullable = CommonVariable.UserID();
            if (userIdNullable == null)
            {
                TempData["ErrorMessage"] = "User session expired. Please log in again.";
                return RedirectToAction("Login", "User");
            }
            int userId = userIdNullable.Value; 
            command.Parameters.AddWithValue("@UserID", userId);

            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            return View(table);
        }
        #endregion

        #region Delete
        public IActionResult QuestionLevelDelete(int QuestionLevelID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_QuestionLevel_DeleteByPK";
                    command.Parameters.Add("@QuestionLevelID", SqlDbType.Int).Value = QuestionLevelID;


                    command.ExecuteNonQuery();
                }

                TempData["SuccessMessage"] = "QuestionLevel deleted successfully.";
                return RedirectToAction("QuestionLevelList");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the QuestionLevel: " + ex.Message;
                return RedirectToAction("QuestionLevelList");
            }
        }
        #endregion
        #region User_DropDown
        public void UserDropDown()
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command2 = connection.CreateCommand();
            command2.CommandType = System.Data.CommandType.StoredProcedure;
            command2.CommandText = "PR_User_SelectForDropDown";
            command2.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariable.UserID();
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
        #region QuestionLevevel_AddEdit
        public IActionResult QuestionLevelAddEdit(QuestionLevelModel model)
        {
            if (!ModelState.IsValid)
                return View("AddQuestionLevel", model);

            string userIdStr = HttpContext.Session.GetString("UserID");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                TempData["ErrorMessage"] = "User session expired. Please log in again.";
                return RedirectToAction("Login", "User");
            }

            using SqlConnection connection = new SqlConnection(configuration.GetConnectionString("ConnectionString"));
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;

            if (model.QuestionLevelID == null)
            {
                command.CommandText = "PR_QuestionLevel_Insert";
                command.Parameters.AddWithValue("@QuestionLevel", model.QuestionLevel);
                command.Parameters.AddWithValue("@UserID", userId);
                command.Parameters.AddWithValue("@Created",
                       model.Created == DateTime.MinValue ? DateTime.Now : model.Created); command.Parameters.AddWithValue("@Modified", DateTime.Now);
            }
            else
            {
                command.CommandText = "PR_QuestionLevel_Update";
                command.Parameters.AddWithValue("@QuestionLevelID", model.QuestionLevelID);
                command.Parameters.AddWithValue("@QuestionLevel", model.QuestionLevel);
                command.Parameters.AddWithValue("@UserID", userId);
                command.Parameters.AddWithValue("@Created", model.Created);
                command.Parameters.AddWithValue("@Modified", DateTime.Now);
            }

            command.ExecuteNonQuery();
            return RedirectToAction("QuestionLevelList");
        }
        #endregion
    }
}