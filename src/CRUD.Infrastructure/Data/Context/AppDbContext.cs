using CRUD.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace CRUD.Infrastructure.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options) { }
    
    public DbSet<User> Users { get; set; }
    
};