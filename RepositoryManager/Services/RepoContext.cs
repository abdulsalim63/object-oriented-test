using Microsoft.EntityFrameworkCore;
using RepositoryManager.Models;

namespace RepositoryManager.Services
{
    class RepoContext : DbContext
    {
        public RepoContext(DbContextOptions<RepoContext> options) : base(options)
        { 
        }

        public DbSet<Item> Items { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Item>()
                .HasKey(e => e.ItemName);

            modelBuilder.Entity<Item>()
                .Property(p => p.ItemName)
                .IsRequired();

            modelBuilder.Entity<Item>()
                .Property(p => p.ItemContent)
                .IsRequired();
        }
    }
}
