using System.ComponentModel.DataAnnotations;

namespace LMS_AspNet.Models
{
    public class NewsLetter
    {
        [Key]
        public int Id { get; set; }
        [EmailAddress]
        public string Email { get; set; }
    }
}
