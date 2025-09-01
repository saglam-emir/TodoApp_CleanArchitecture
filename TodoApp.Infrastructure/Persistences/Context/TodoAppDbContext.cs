using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TodoApp.Domain.Models;
using TodoApp.Domain.ValueObjects;

namespace TodoApp.Infrastructure.Persistences.Context
{
    public class TodoAppDbContext : IdentityDbContext<User>
    {
        public TodoAppDbContext(DbContextOptions<TodoAppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Todo> Todos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Identity tabloları

            // Todo Key
            modelBuilder.Entity<Todo>()
                .HasKey(t => t.Id);

            // Title ValueObject -> string
            modelBuilder.Entity<Todo>()
                .Property(t => t.Title)
                .HasConversion(
                    v => v.Value,
                    v => new Title(v)
                )
                .IsRequired()
                .HasMaxLength(100);

            // Description ValueObject -> string (nullable)
            modelBuilder.Entity<Todo>()
                .Property(t => t.Description)
                .HasConversion(
                    v => v != null ? v.Value : null,
                    v => v != null ? new Description(v) : null
                )
                .HasMaxLength(500);

            // DateRange ValueObject (Owned Type)
            modelBuilder.Entity<Todo>()
                .OwnsOne(t => t.DateRange, dr =>
                {
                    dr.Property(p => p.StartDate).HasColumnName("StartDate");
                    dr.Property(p => p.EndDate).HasColumnName("EndDate");
                });


            // Guid <-> string conversion for OwnerId
            var guidToStringConverter = new ValueConverter<Guid, string>(
                g => g.ToString(),           // Guid → string (db'ye kaydet)
                s => Guid.Parse(s)           // string → Guid (db'den oku)
            );
            // *** OwnerId: Zorunlu + Varsayılan DEĞER YOK ***
            modelBuilder.Entity<Todo>()
                .Property(t => t.OwnerId)
                .HasConversion(guidToStringConverter)
                .IsRequired()                    // NOT NULL
                .HasMaxLength(450);              // Identity Id ile uyumlu (nvarchar(450))

            // Todo -> User ilişkisi (User tarafında koleksiyon yok)
            modelBuilder.Entity<Todo>()
                .Property(t => t.OwnerId)
                .IsRequired();
        }
    }
}
