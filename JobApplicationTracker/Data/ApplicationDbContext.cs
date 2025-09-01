using Microsoft.EntityFrameworkCore;
using JobApplicationTracker.Entities;

namespace JobApplicationTracker.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Job> Jobs { get; set; }
    }
}