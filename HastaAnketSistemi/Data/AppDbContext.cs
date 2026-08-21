using Microsoft.EntityFrameworkCore;
using HastaAnketSistemi.Models;

namespace HastaAnketSistemi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
    }
}