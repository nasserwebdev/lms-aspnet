using LMS_AspNet.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LMS_AspNet.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet <Teachers> Teachers { get; set; }
        public DbSet <Students> Students { get; set; }
        public DbSet <ContactForm> ContactForm { get; set; }
        public DbSet<NewsLetter> NewsLetter { get; set; }
    }
}
