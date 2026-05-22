namespace BookStoreWeek2.Mvc.ViewModels;

public class BookDetailViewModel
{
    public int Id { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int MinRequiredStock { get; set; }
    public DateTime LastUpdatedAt { get; set; }

    public string FormattedPrice => $"{Price:N0} VND";
    public string FormattedTotalValue => $"{(Price * StockQuantity):N0} VND";
    public string FormattedDate => LastUpdatedAt.ToString("dd/MM/yyyy HH:mm");

    // Khuyến nghị vận hành chuỗi cung ứng dựa trên logic tồn kho
    public string RestockSuggestion => StockQuantity <= 0 
        ? "Mức độ: NGUY CẤP! Đầu sách này đã hết hoàn toàn trên kệ. Yêu cầu phòng mua hàng liên hệ khẩn cấp nhà xuất bản để nhập lô mới." 
        : (StockQuantity <= MinRequiredStock ? $"Mức độ: CẢNH BÁO. Số lượng hiện tại ({StockQuantity} cuốn) đã chạm ngưỡng an toàn tối thiểu ({MinRequiredStock} cuốn). Cần lên kế hoạch tái đặt hàng." : "Mức độ: ỔN ĐỊNH. Trữ lượng đầy đủ, đảm bảo phục vụ tốt nhu cầu thị trường thương mại.");
}