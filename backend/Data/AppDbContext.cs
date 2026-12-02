using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

// Lớp kết nối database (Entity Framework Core)
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}
