using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // TaskItem config
            modelBuilder.Entity<TaskItem>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Title).IsRequired().HasMaxLength(200);
                e.Property(x => x.Description).HasMaxLength(1000);
                e.Property(x => x.Status).HasConversion<int>();
                e.Property(x => x.Priority).HasConversion<int>();
                e.HasQueryFilter(x => !x.IsDeleted);
                e.HasOne(x => x.Category)
                 .WithMany(c => c.Tasks)
                 .HasForeignKey(x => x.CategoryId)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // Category config
            modelBuilder.Entity<Category>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).IsRequired().HasMaxLength(100);
                e.Property(x => x.ColorHex).HasMaxLength(7);
                e.HasQueryFilter(x => !x.IsDeleted);
            });

            // Seed Data
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Work", ColorHex = "#6366f1", CreatedAt = DateTime.UtcNow },
                new Category { Id = 2, Name = "Personal", ColorHex = "#10b981", CreatedAt = DateTime.UtcNow },
                new Category { Id = 3, Name = "Urgent", ColorHex = "#ef4444", CreatedAt = DateTime.UtcNow }
            );
        }
    }
}