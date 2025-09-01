using Microsoft.AspNetCore.Mvc;
using QuizProject.Models;
using System.Data.SqlClient;
using System.Data;

namespace QuizProject.Controllers
{
   
    public class UserController : Controller

    {
        private readonly IConfiguration configuration;

        public UserController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        public IActionResult UserLogin(UserLoginModel userLoginModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string connectionString = this.configuration.GetConnectionString("ConnectionString");
                    using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                    {
                        sqlConnection.Open();
                        SqlCommand sqlCommand = new SqlCommand("PR_User_Login", sqlConnection);
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        sqlCommand.Parameters.AddWithValue("@UserName", userLoginModel.UserName);
                        sqlCommand.Parameters.AddWithValue("@Password", userLoginModel.Password);

                        SqlDataReader reader = sqlCommand.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        if (dt.Columns.Contains("StatusCode"))
                        {
                            string statusCode = dt.Rows[0]["StatusCode"].ToString();
                            if (statusCode == "-1")
                                ModelState.AddModelError("UserName", "Username does not exist.");
                            else if (statusCode == "-2")
                                ModelState.AddModelError("Password", "Incorrect password.");

                            return View("Login", userLoginModel);
                        }
                        else if (dt.Rows.Count > 0)
                        {
                           
                            DataRow dr = dt.Rows[0];
                            HttpContext.Session.SetString("UserID", dr["UserID"].ToString());
                            HttpContext.Session.SetString("UserName", dr["UserName"].ToString());

                            return RedirectToAction("Index", "Home"); 
                        }
                        else
                        {
                            TempData["LoginError"] = "Unknown error. Please try again.";
                            return RedirectToAction("Login");
                        }
                    }
                }
                else
                {
                    TempData["LoginError"] = "Please fill all required fields.";
                    return RedirectToAction("Login");
                }
            }
            catch (Exception ex)
            {
                TempData["LoginError"] = "Error: " + ex.Message;
                return RedirectToAction("Login");
            }
        }




        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("UserLogin", "User");
        }
        public IActionResult UserRegister(UserRegisterModel userRegisterModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string connectionString = this.configuration.GetConnectionString("ConnectionString");
                    SqlConnection sqlConnection = new SqlConnection(connectionString);
                    sqlConnection.Open();
                    SqlCommand sqlCommand = sqlConnection.CreateCommand();
                    sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                    sqlCommand.CommandText = "PR_User_Register";
                    sqlCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = userRegisterModel.UserName;
                    sqlCommand.Parameters.Add("@Password", SqlDbType.VarChar).Value = userRegisterModel.Password;
                    sqlCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = userRegisterModel.Email;
                    sqlCommand.Parameters.Add("@Mobile", SqlDbType.VarChar).Value = userRegisterModel.Mobile;
                    sqlCommand.ExecuteNonQuery();
                    return RedirectToAction("Login", "User");
                }
            }
            catch (Exception e)
            {
                TempData["ErrorMessage"] = e.Message;
                return RedirectToAction("Register");
            }
            return RedirectToAction("Register");
        }
    }
}



