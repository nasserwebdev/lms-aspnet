using System.ComponentModel.DataAnnotations;

namespace LMS_AspNet.Models
{
    public class Teachers
    {
        [Key]
        public int TeacherId { get; set; }
        [Required]
        public string TeacherFirstName { get; set; }
        [Required]
        public string TeacherLastName { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid Format")]

        public string TeacherEmail { get; set; }
        [Required]
        public string TeacherPhone { get; set; }
    }
}
