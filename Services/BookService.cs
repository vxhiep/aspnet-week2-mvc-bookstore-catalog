using BookStoreWeek2.Mvc.Models;
using BookStoreWeek2.Mvc.ViewModels;

namespace BookStoreWeek2.Mvc.Services;

public class BookService
{
    private readonly List<Book> _books = new()
    {
        new Book { Id = 1, Isbn = "978-0132350884", Title = "Clean Code", Category = "Technology", Author = "Robert C. Martin", Price = 450000, StockQuantity = 25, MinRequiredStock = 5, LastUpdatedAt = new DateTime(2026, 5, 10, 8, 30, 0) },
        new Book { Id = 2, Isbn = "978-0134494166", Title = "Design Patterns", Category = "Technology", Author = "Erich Gamma", Price = 620000, StockQuantity = 4, MinRequiredStock = 5, LastUpdatedAt = new DateTime(2026, 5, 12, 14, 15, 0) },
        new Book { Id = 3, Isbn = "978-0321125217", Title = "Domain-Driven Design", Category = "Architecture", Author = "Eric Evans", Price = 750000, StockQuantity = 0, MinRequiredStock = 3, LastUpdatedAt = new DateTime(2026, 5, 15, 9, 0, 0) },
        new Book { Id = 4, Isbn = "978-0131103628", Title = "The C Programming Language", Category = "Programming", Author = "Dennis Ritchie", Price = 280000, StockQuantity = 12, MinRequiredStock = 4, LastUpdatedAt = new DateTime(2026, 5, 18, 16, 45, 0) },
        new Book { Id = 5, Isbn = "978-0201616224", Title = "The Pragmatic Programmer", Category = "Methodology", Author = "Andrew Hunt", Price = 510000, StockQuantity = 2, MinRequiredStock = 6, LastUpdatedAt = new DateTime(2026, 5, 20, 11, 20, 0) }
    };

    public List<Book> GetAllBooks() => _books;

    public Book? GetBookById(int id) => _books.FirstOrDefault(b => b.Id == id);

    public BookStatsViewModel GetInventoryStats()
    {
        return new BookStatsViewModel
        {
            TotalBookTypes = _books.Count,
            TotalPhysicalBooks = _books.Sum(b => b.StockQuantity),
            TotalInventoryValue = _books.Sum(b => b.Price * b.StockQuantity),
            OutOfStockCount = _books.Count(b => b.StockQuantity <= 0),
            LowStockCount = _books.Count(b => b.StockQuantity > 0 && b.StockQuantity <= b.MinRequiredStock)
        };
    }

    // --- THÊM MỚI CHO LAB03 ---
    public List<Book> Search(string? keyword, decimal? minPrice)
    {
        var query = _books.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(book =>
                book.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                book.Category.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                book.Isbn.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                book.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (minPrice.HasValue)
        {
            query = query.Where(book => book.Price >= minPrice.Value);
        }

        return query.ToList();
    }

    public Book Create(BookCreateViewModel model)
    {
        var newId = _books.Count == 0 
            ? 1 
            : _books.Max(book => book.Id) + 1;

        var book = new Book
        {
            Id = newId,
            Isbn = $"ISBN-{newId:000}", // Tự sinh mã ISBN mẫu
            Title = model.Title,
            Category = model.Category,
            Author = model.Author,
            Price = model.Price,
            StockQuantity = model.StockQuantity,
            MinRequiredStock = model.MinRequiredStock,
            LastUpdatedAt = DateTime.Now
        };

        _books.Add(book);
        return book;
    }
}