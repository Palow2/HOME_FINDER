using HOME_FINDER.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HOME_FINDER.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {   
        }
        public DbSet<Messages> Messages { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<Agent> Agents { get; set; }
      
    }
}
