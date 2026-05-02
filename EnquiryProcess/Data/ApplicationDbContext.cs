using Microsoft.EntityFrameworkCore;
using EnquiryProcess.Models.Entities;

namespace EnquiryProcess.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<StudentEnquiry> StudentEnquiries { get; set; }
    }
}