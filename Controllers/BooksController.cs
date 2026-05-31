using Microsoft.AspNetCore.Mvc;
using BookStoreWeek2.Mvc.Services;
using BookStoreWeek2.Mvc.ViewModels;
using BookStoreWeek2.Mvc.Models; // <-- THÊM DÒNG NÀY

namespace BookStoreWeek2.Mvc.Controllers;

public class BooksController : Controller
{
    private readonly BookService _bookService;

    public BooksController(BookService bookService)
    {
        _bookService = bookService;
    }

    // Hàm chuyển đổi nội bộ giúp tái sử dụng từ Lab02
    private BookListItemViewModel ToListItemViewModel(Book b)
    {
        return new BookListItemViewModel
        {
            Id = b.Id,
            Isbn = b.Isbn,
            Title = b.Title,
            Category = b.Category,
            Price = b.Price,
            StockQuantity = b.StockQuantity,
            MinRequiredStock = b.MinRequiredStock
        };
    }

    // 1. GET: /Books (Đã sửa đổi để dùng giao diện Grid Card và hỗ trợ hiển thị TempData thông báo)
    public IActionResult Index()
    {
        var booksViewModel = _bookService.GetAllBooks()
            .Select(ToListItemViewModel)
            .ToList();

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

    // --- CÁC ACTION THÊM MỚI CHO LAB03 ---

    // 8. GET: /Books/Search?keyword=...&minPrice=...
    [HttpGet]
    public IActionResult Search(string? keyword, decimal? minPrice)
    {
        var books = _bookService.Search(keyword, minPrice)
            .Select(ToListItemViewModel)
            .ToList();

        var viewModel = new BookSearchViewModel
        {
            Keyword = keyword ?? "",
            MinPrice = minPrice,
            Books = books
        };

        return View(viewModel);
    }

    // 9. GET: /Books/Create
    [HttpGet]
    public IActionResult Create()
    {
        var viewModel = new BookCreateViewModel
        {
            StockQuantity = 1,
            MinRequiredStock = 1
        };

        return View(viewModel);
    }

    // 10. POST: /Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(BookCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _bookService.Create(model);
        TempData["SuccessMessage"] = "Đã thêm ấn phẩm sách mới vào hệ thống thành công.";
        return RedirectToAction(nameof(Index));
    }
}