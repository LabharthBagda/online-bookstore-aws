using BookstoreAws.Data;
using BookstoreAws.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreAws.Services;

public class BookService : IBookService
{
    private readonly ApplicationDbContext _db;

    public BookService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Book>> SearchAsync(string? query, int? categoryId)
    {
        var books = _db.Books.Include(b => b.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim();
            books = books.Where(b =>
                b.Title.Contains(term) ||
                b.Author.Contains(term) ||
                b.ISBN.Contains(term) ||
                (b.Category != null && b.Category.Name.Contains(term)));
        }

        if (categoryId.HasValue)
        {
            books = books.Where(b => b.CategoryId == categoryId.Value);
        }

        return await books.OrderBy(b => b.Title).ToListAsync();
    }

    public Task<Book?> GetByIdAsync(int id)
    {
        return _db.Books.Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync()
    {
        return await _db.Categories.OrderBy(c => c.Name).ToListAsync();
    }
}
