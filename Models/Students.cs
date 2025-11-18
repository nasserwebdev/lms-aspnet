using System.ComponentModel.DataAnnotations;

namespace LMS_AspNet.Models
{
    public class Students
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        public string StudentFirstName { get; set; }
        [Required]
        public string StudentLastName { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid Format")]
        public string StudentEmail { get; set; }
        [Required]
        public string StudentPhone { get; set; }
    }
}
