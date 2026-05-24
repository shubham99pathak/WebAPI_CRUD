using Microsoft.EntityFrameworkCore;
using WebAPI_CRUD.Models;

namespace WebAPI_CRUD.Data
{
    public class WebAPIDbContext : DbContext
    {
        public WebAPIDbContext(DbContextOptions<WebAPIDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> User { get; set; }
    }
}