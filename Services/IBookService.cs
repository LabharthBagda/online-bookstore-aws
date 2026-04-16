using BookstoreAws.Models;

namespace BookstoreAws.Services;

public interface IBookService
{
    Task<IReadOnlyList<Book>> SearchAsync(string? query, int? categoryId);
    Task<Book?> GetByIdAsync(int id);
    Task<IReadOnlyList<Category>> GetCategoriesAsync();
}
