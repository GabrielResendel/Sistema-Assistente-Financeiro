using FinaceAssistWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace FinaceAssistWeb.Data
{
    public class ContextDb : DbContext
    {
        public ContextDb(DbContextOptions<ContextDb> Options)
            : base(Options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Expenses> Expense { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserComplement> UserComplements { get; set; }
        public DbSet<FixedExpenses> FixedExpense { get; set; }
        public DbSet<Revenues> Revenue { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .HasOne(c => c.User)
                .WithMany(u => u.Categories)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }

    }

}
