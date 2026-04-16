using BookstoreAws.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookstoreAws.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookingOrder> BookingOrders => Set<BookingOrder>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();

        builder.Entity<Book>()
            .HasIndex(b => b.ISBN)
            .IsUnique();

        builder.Entity<Book>()
            .HasOne(b => b.Category)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<BookingOrder>()
            .HasOne(o => o.User)
            .WithMany(u => u.BookingOrders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<BookingOrder>()
            .HasOne(o => o.Book)
            .WithMany(b => b.BookingOrders)
            .HasForeignKey(o => o.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<BookingOrder>()
            .Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(30);
    }
}
