using PlayboxAPI.Entity;
using Microsoft.EntityFrameworkCore;

namespace PlayboxAPI.Data;

public class ApplicationDbContext:DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    public DbSet<Usuario> Usuarios { get; set; }
    
}