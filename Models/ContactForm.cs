using System.ComponentModel.DataAnnotations;

namespace LMS_AspNet.Models
{
    public class ContactForm
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [EmailAddress(ErrorMessage ="Invalid Format")]
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
    }
}
