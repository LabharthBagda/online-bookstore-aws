using BookstoreAws.Models;

namespace BookstoreAws.ViewModels;

public class BookSearchViewModel
{
    public string? Query { get; set; }
    public string? CategoryId { get; set; }
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
    public IReadOnlyList<Book> Books { get; set; } = Array.Empty<Book>();
}
