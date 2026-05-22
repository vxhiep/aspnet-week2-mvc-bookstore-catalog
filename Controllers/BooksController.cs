using BookStoreWeek2.Mvc.Services;
using BookStoreWeek2.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreWeek2.Mvc.Controllers;

public class BooksController : Controller
{
    private readonly BookService _bookService;

    // Kỹ thuật Constructor Injection nạp dịch vụ đã đăng ký trong IoC Container
    public BooksController(BookService bookService)
    {
        _bookService = bookService;
    }

    // 1. GET: /Books
    public IActionResult Index()
    {
        var booksViewModel = _bookService.GetAllBooks().Select(b => new BookListItemViewModel
        {
            Id = b.Id,
            Isbn = b.Isbn,
            Title = b.Title,
            Category = b.Category,
            Price = b.Price,
            StockQuantity = b.StockQuantity,
            MinRequiredStock = b.MinRequiredStock
        }).ToList();

        return View(booksViewModel);
    }

    // 2. GET: /Books/Detail/{id}
    public IActionResult Detail(int id)
    {
        var book = _bookService.GetBookById(id);
        if (book == null)
        {
            return NotFound($"Hệ thống không tìm thấy đầu sách thương mại mang mã định danh: {id}");
        }

        var detailViewModel = new BookDetailViewModel
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            Category = book.Category,
            Author = book.Author,
            Price = book.Price,
            StockQuantity = book.StockQuantity,
            MinRequiredStock = book.MinRequiredStock,
            LastUpdatedAt = book.LastUpdatedAt
        };

        return View(detailViewModel);
    }

    // 3. GET: /Books/Stats
    public IActionResult Stats()
    {
        var statsViewModel = _bookService.GetInventoryStats();
        return View(statsViewModel);
    }

    // 4. GET: /Books/WelcomeText -> Trả về ContentResult
    public IActionResult WelcomeText()
    {
    // Thêm định dạng charset=utf-8 để ép trình duyệt hiển thị đúng tiếng Việt
        return Content("Hệ thống quản lý Mini Bookstore Catalog MVC v1.0 hân hoan chào mừng nhân viên điều phối kho!", "text/plain; charset=utf-8");
    }

    // 5. GET: /Books/BookJson -> Trả về JsonResult
    public IActionResult BookJson()
    {
        var simplifiedData = _bookService.GetAllBooks().Select(b => new { b.Isbn, b.Title, b.Price });
        return Json(simplifiedData);
    }

    // 6. GET: /Books/GoToCatalog -> Chuyển hướng luồng xử lý
    public IActionResult GoToCatalog()
    {
        return RedirectToAction(nameof(Index));
    }

    // 7. GET: /Books/Force404 -> Ép trả về NotFound chủ động để kiểm thử
    public IActionResult Force404()
    {
        return NotFound("Yêu cầu kiểm thử: Trả về mã trạng thái lỗi HTTP 404 từ hệ thống.");
    }
}