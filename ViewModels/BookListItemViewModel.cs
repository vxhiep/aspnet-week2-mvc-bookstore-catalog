namespace BookStoreWeek2.Mvc.ViewModels;

public class BookListItemViewModel
{
    public int Id { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int MinRequiredStock { get; set; }

    // Các thuộc tính tự động tính toán (Computed Properties) giảm tải cho View
    public string FormattedPrice => $"{Price:N0} VND";
    public decimal TotalValue => Price * StockQuantity;
    public string FormattedTotalValue => $"{TotalValue:N0} VND";

    // Đóng gói logic xử lý trạng thái hiển thị nghiệp vụ
    public string StockStatus => StockQuantity <= 0 ? "Hết hàng" : (StockQuantity <= MinRequiredStock ? "Sách sắp hết" : "Sẵn sàng bán");
    public string BadgeClass => StockQuantity <= 0 ? "badge badge-danger text-white bg-danger" : (StockQuantity <= MinRequiredStock ? "badge badge-warning text-dark bg-warning" : "badge badge-success text-white bg-success");
}