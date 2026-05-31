using System.ComponentModel.DataAnnotations;

namespace BookStoreWeek2.Mvc.ViewModels; // Cực kỳ quan trọng: phải đúng namespace này

public class BookCreateViewModel
{
    [Required(ErrorMessage = "Tên sách không được để trống")]
    [StringLength(100, ErrorMessage = "Tên sách không được vượt quá 100 ký tự")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Thể loại sách không được để trống")]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Tác giả biên soạn không được để trống")]
    public string Author { get; set; } = "";

    [Range(1000, 100000000, ErrorMessage = "Giá bán phải từ 1.000 đến 100.000.000 VND")]
    public decimal Price { get; set; }

    [Range(0, 10000, ErrorMessage = "Số lượng tồn kho phải từ 0 đến 10.000")]
    public int StockQuantity { get; set; }

    [Range(0, 10000, ErrorMessage = "Mức tồn tối thiểu phải từ 0 đến 10.000")]
    public int MinRequiredStock { get; set; }
}