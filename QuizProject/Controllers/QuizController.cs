using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Data;
using QuizProject.Models;
using Microsoft.Extensions.Configuration;
using System.ComponentModel;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;
using System.Drawing;

namespace QuizProject.Controllers
{
    [CheckAccess]
    public class Quiz : Controller
    {
        private IConfiguration configuration;

        public Quiz(IConfiguration _configuration)
        {
            configuration = _configuration;
        }
        public IActionResult Index()
        {
            return View();
        }

        #region SelectAll
        public IActionResult QuizList(string? QuizName, int? MinQuestion, int? MaxQuestion, DateTime? FromQuizDate, DateTime? ToQuizDate)
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                SqlCommand command;

                bool isSearch = !string.IsNullOrEmpty(QuizName) || MinQuestion.HasValue || MaxQuestion.HasValue || FromQuizDate.HasValue || ToQuizDate.HasValue;

                if (isSearch)
                {
                    command = new SqlCommand("PR_Quiz_Search", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserID", CommonVariable.UserID());
                    command.Parameters.AddWithValue("@QuizName", (object?)QuizName ?? DBNull.Value);
                    command.Parameters.AddWithValue("@MinQuestion", (object?)MinQuestion ?? DBNull.Value);
                    command.Parameters.AddWithValue("@MaxQuestion", (object?)MaxQuestion ?? DBNull.Value);
                    command.Parameters.AddWithValue("@FromQuizDate", (object?)FromQuizDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ToQuizDate", (object?)ToQuizDate ?? DBNull.Value);
                }
                else
                {
                    command = new SqlCommand("PR_Quiz_SelectAll", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserID", CommonVariable.UserID());
                }

                SqlDataReader reader = command.ExecuteReader();
                DataTable table = new DataTable();
                table.Load(reader);
                return View(table);
            }
        }

        #endregion

        public IActionResult QuizAddEdit(int QuizID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");


                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("PR_Quiz_SelectByPK", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@QuizID", QuizID);
                        SqlDataReader reader = command.ExecuteReader();
                        DataTable table = new DataTable();
                        table.Load(reader);
                        QuizModel quizModel = new QuizModel();

                        if (table.Rows.Count > 0)
                        {
                            DataRow dataRow = table.Rows[0];
                            quizModel.QuizID = Convert.ToInt32(dataRow["QuizID"]);
                            quizModel.QuizName = dataRow["QuizName"].ToString();
                            quizModel.TotalQuestions = dataRow["TotalQuestions"].ToString();
                            quizModel.QuizDate = Convert.ToDateTime(dataRow["QuizDate"]);

                        }

                        return View("QuizAddEdit", quizModel);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while fetching question details: " + ex.Message;
                return RedirectToAction("QuizList");
            }
        }
        public IActionResult QuizSave(QuizModel quizModel)
        {
            if (!ModelState.IsValid)
            {

                return View("QuizAddEdit", quizModel);
            }

            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(quizModel.QuizID == null ? "PR_Quiz_Insert" : "PR_Quiz_Update", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        if (quizModel.QuizID != null)
                        {
                            command.Parameters.Add("@QuizID", SqlDbType.Int).Value = quizModel.QuizID;
                        }
                        command.Parameters.Add("@Quizname", SqlDbType.VarChar).Value = quizModel.QuizName;
                        command.Parameters.Add("@TotalQuestions", SqlDbType.VarChar).Value = quizModel.TotalQuestions;
                        command.Parameters.Add("@QuizDate", SqlDbType.DateTime).Value =
                            quizModel.QuizDate < new DateTime(1753, 1, 1) ? DateTime.Now : quizModel.QuizDate;
                        command.Parameters.AddWithValue("@UserID", CommonVariable.UserID());
                        command.Parameters.Add("@Created", SqlDbType.DateTime).Value = DateTime.Now;
                        command.Parameters.Add("@Modified", SqlDbType.DateTime).Value = DateTime.Now;
                        command.ExecuteNonQuery();
                    }
                }
                TempData["SuccessMessage"] = "Quiz saved successfully.";
                return RedirectToAction("QuizList");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while saving the quiz: " + ex.Message;
                return View("QuizAddEdit", quizModel);
            }
        }

        public IActionResult QuizDelete(int QuizID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_Quiz_DeleteByPK";
                    command.Parameters.Add("@QuizID", SqlDbType.Int).Value = QuizID;


                    command.ExecuteNonQuery();
                }

                TempData["SuccessMessage"] = "Quiz deleted successfully.";
                return RedirectToAction("QuizList");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the Quiz: " + ex.Message;
                return RedirectToAction("QuizList");
            }
        }





        public IActionResult QuizExportToExcel()
        {

            string connectionString = configuration.GetConnectionString("ConnectionString");
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = connection.CreateCommand(); 
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.CommandText = "PR_Quiz_SelectAll";
            command.Parameters.AddWithValue("@UserID", CommonVariable.UserID());

            SqlDataReader reader = command.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("QuizData");

                // Header
                worksheet.Cells[1, 1].Value = "Quiz Name";
                worksheet.Cells[1, 2].Value = "Total Questions";
                worksheet.Cells[1, 3].Value = "Quiz Date";

                // Data
                int row = 2;
                foreach (DataRow rowItem in dataTable.Rows)
                {
                    worksheet.Cells[row, 1].Value = rowItem["QuizName"];
                    worksheet.Cells[row, 2].Value = rowItem["TotalQuestions"];
                    worksheet.Cells[row, 3].Value = Convert.ToDateTime(rowItem["QuizDate"]).ToString("yyyy-MM-dd");
                    row++;
                }

      

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string fileName = $"QuizList-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

    }
}



