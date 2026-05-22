using BookStoreWeek2.Mvc.Models;
using BookStoreWeek2.Mvc.ViewModels;

namespace BookStoreWeek2.Mvc.Services;

public class BookService
{
    // Giả lập cơ sở dữ liệu lưu giữ trong bộ nhớ RAM (In-Memory Data)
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
}