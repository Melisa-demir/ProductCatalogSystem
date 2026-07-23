using System.Data.Common;
using AuthService.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Data
{
    public class AuthDbContext : DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options)
             : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
    }
}
