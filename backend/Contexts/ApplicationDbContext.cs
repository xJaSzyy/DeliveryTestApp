using backend.Models.City;
using backend.Models.Order;
using Microsoft.EntityFrameworkCore;

namespace backend.Contexts;

public class ApplicationDbContext : DbContext
{
    /// <summary>
    /// Заказы
    /// </summary>
    public virtual DbSet<Order> Orders { get; set; } = null!;
    
    /// <summary>
    /// Города
    /// </summary>
    public virtual DbSet<City> Cities { get; set; } = null!;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        
    }
}