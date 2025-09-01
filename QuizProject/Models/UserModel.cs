using System.ComponentModel.DataAnnotations;

namespace QuizProject.Models
{
    public class UserModel
    {
        public string UserId { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public string Email { get; set; }

        public string Mobile { get; set; }

        public string IsActive { get; set; }

        public string IsAdmin { get; set; }
    }
    public class UserLoginModel
    {
        [Required(ErrorMessage ="Invalid User Name")]
        public string UserName { get; set; }
        [Required(ErrorMessage ="Invalid Password")]
        public string Password { get; set; }
    }
    public class UserRegisterModel
    {
        public int? UserID { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mobile Number must be 10 digit.")]
        public string Mobile { get; set; }   
    }
    public class UserDropDownModel
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
    }
}
