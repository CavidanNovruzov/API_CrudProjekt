using Microsoft.EntityFrameworkCore;
using API_CrudProject.Entitties;    

namespace API_CrudProject.Data;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Product> Products { get; set; }
}
