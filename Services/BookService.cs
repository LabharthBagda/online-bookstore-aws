using BookstoreAws.Data;
using BookstoreAws.Models;
using MongoDB.Driver;

namespace BookstoreAws.Services;

public class BookService : IBookService
{
    private readonly MongoDbContext _db;

    public BookService(MongoDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Book>> SearchAsync(string? query, string? categoryId)
    {
        var categories = await _db.Categories.Find(FilterDefinition<Category>.Empty).ToListAsync();
        var categoryMap = categories.Where(c => c.Id is not null).ToDictionary(c => c.Id!, c => c);
        var filter = Builders<Book>.Filter.Empty;

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim();
            var matchingCategoryIds = categories
                .Where(c => c.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
                .Select(c => c.Id!)
                .ToList();

            filter &= Builders<Book>.Filter.Or(
                Builders<Book>.Filter.Regex(b => b.Title, new MongoDB.Bson.BsonRegularExpression(term, "i")),
                Builders<Book>.Filter.Regex(b => b.Author, new MongoDB.Bson.BsonRegularExpression(term, "i")),
                Builders<Book>.Filter.Regex(b => b.ISBN, new MongoDB.Bson.BsonRegularExpression(term, "i")),
                Builders<Book>.Filter.In(b => b.CategoryId, matchingCategoryIds));
        }

        if (!string.IsNullOrWhiteSpace(categoryId))
        {
            filter &= Builders<Book>.Filter.Eq(b => b.CategoryId, categoryId);
        }

        var books = await _db.Books.Find(filter).SortBy(b => b.Title).ToListAsync();
        foreach (var book in books)
        {
            if (categoryMap.TryGetValue(book.CategoryId, out var category))
            {
                book.Category = category;
            }
        }

        return books;
    }

    public async Task<Book?> GetByIdAsync(string id)
    {
        var book = await _db.Books.Find(b => b.Id == id).FirstOrDefaultAsync();
        if (book is not null)
        {
            book.Category = await _db.Categories.Find(c => c.Id == book.CategoryId).FirstOrDefaultAsync();
        }

        return book;
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync()
    {
        return await _db.Categories.Find(FilterDefinition<Category>.Empty).SortBy(c => c.Name).ToListAsync();
    }
}
