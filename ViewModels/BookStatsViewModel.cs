namespace BookStoreWeek2.Mvc.ViewModels;

public class BookStatsViewModel
{
    public int TotalBookTypes { get; set; }
    public int TotalPhysicalBooks { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public int OutOfStockCount { get; set; }
    public int LowStockCount { get; set; }

    public string FormattedTotalValue => $"{TotalInventoryValue:N0} VND";
}