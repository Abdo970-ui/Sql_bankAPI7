using Microsoft.EntityFrameworkCore;
using Sql_bankAPI7.Models;

namespace Sql_bankAPI7.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        // Define your DbSets for your entities here
        // Example:
        // public DbSet<YourEntity> YourEntities { get; set; }


         public DbSet<Transactions> tbl_Transactions { get; set; }
         public DbSet<User> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Transactions>(tran =>
            {
                tran.HasKey(t => t.TR_ID);
            });
            modelBuilder.Entity<User>(user =>
            {
                user.HasKey(u => u.Id);
            });
        }
    }
}
