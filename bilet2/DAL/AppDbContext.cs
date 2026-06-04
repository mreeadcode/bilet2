using bilet2.Models;
using Microsoft.EntityFrameworkCore;

namespace bilet2.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }


        public DbSet<Game> Games { get; set; }
        
    }
}
