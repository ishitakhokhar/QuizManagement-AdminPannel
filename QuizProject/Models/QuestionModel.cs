using System.ComponentModel.DataAnnotations;

namespace QuizProject.Models
{
    public class QuestionModel
    {
        public int? QuestionID { get; set; }

        [Required(ErrorMessage = "Please enter the question text.")]
        [StringLength(500, ErrorMessage = "Question text cannot exceed 500 characters.")]
        public string QuestionText { get; set; }

        [Required(ErrorMessage = "Please select a question level.")]
        public int QuestionLevelID { get; set; }

        [Required(ErrorMessage = "Please enter Option A.")]
        [StringLength(200, ErrorMessage = "Option A cannot exceed 200 characters.")]
        public string OptionA { get; set; }

        [Required(ErrorMessage = "Please enter Option B.")]
        [StringLength(200, ErrorMessage = "Option B cannot exceed 200 characters.")]
        public string OptionB { get; set; }

        [Required(ErrorMessage = "Please enter Option C.")]
        [StringLength(200, ErrorMessage = "Option C cannot exceed 200 characters.")]
        public string OptionC { get; set; }

        [Required(ErrorMessage = "Please enter Option D.")]
        [StringLength(200, ErrorMessage = "Option D cannot exceed 200 characters.")]
        public string OptionD { get; set; }

        [Required(ErrorMessage = "Please specify the correct option.")]
        [RegularExpression("^[A-D]$", ErrorMessage = "Correct option must be A, B, C, or D.")]
        public string CorrectOption { get; set; }

        [Required(ErrorMessage = "Please enter the question marks.")]
        [Range(1, 100, ErrorMessage = "Question marks must be between 1 and 100.")]
        public int QuestionMarks { get; set; }

        [Required(ErrorMessage = "Please specify if the question is active.")]
        [Range(0, 1, ErrorMessage = "IsActive must be 0 (inactive) or 1 (active).")]
        public int IsActive { get; set; }

        [Required(ErrorMessage = "User ID is required.")]
        public int UserID { get; set; }

        [Required(ErrorMessage = "Created timestamp is required.")]
        public int Created { get; set; }

        [Required(ErrorMessage = "Modified timestamp is required.")]
        public int Modified { get; set; }
    }
    public class QuestionDropDownModel
    {
        public int QuestionID { get; set; }
        public string QuestionText { get; set; }
    }
}
