using ClipForge.Api.Models.Entites;
using Microsoft.EntityFrameworkCore;

namespace ClipForge.Api.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Video> Video { get; set; }
    }
}
