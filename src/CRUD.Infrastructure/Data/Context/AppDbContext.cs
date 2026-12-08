using CRUD.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity;
using DbContext = Microsoft.EntityFrameworkCore.DbContext;

namespace CRUD.Infrastructure.Data.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        
        

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=PC-WENDELL\SQLEXPRESS;Database=CRUD;Trusted_Connection=True;ConnectRetryCount=0");  //Password=your_password;
        }
    }
}
