using BookstoreAws.Models;

namespace BookstoreAws.Services;

public interface IBookService
{
    Task<IReadOnlyList<Book>> SearchAsync(string? query, string? categoryId);
    Task<Book?> GetByIdAsync(string id);
    Task<IReadOnlyList<Category>> GetCategoriesAsync();
}
