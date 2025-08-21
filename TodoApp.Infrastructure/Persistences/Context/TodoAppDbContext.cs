using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Models;
using TodoApp.Domain.ValueObjects;

namespace TodoApp.Infrastructure.Persistences.Context
{
    public class TodoAppDbContext : DbContext
    {
        public TodoAppDbContext(DbContextOptions<TodoAppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Todo> Todos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Todo>().HasKey(t => t.Id);

            modelBuilder.Entity<Todo>()
                .Property(t => t.Title)
                .HasConversion(
                    v => v.Value, // Title ValueObject -> string
                    v => new Title(v)
                )
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Todo>()
                .Property(t => t.Description)
                .HasConversion(
                    v => v != null ? v.Value : null,
                    v => v != null ? new Description(v) : null
                )
                .HasMaxLength(500);

            // ✅ DateRange’i Value Object (Owned Type) olarak ayarla
            modelBuilder.Entity<Todo>()
                .OwnsOne(t => t.DateRange, dr =>
                {
                    dr.Property(p => p.StartDate).HasColumnName("StartDate");
                    dr.Property(p => p.EndDate).HasColumnName("EndDate");
                });


            base.OnModelCreating(modelBuilder);
        }
    }
}
