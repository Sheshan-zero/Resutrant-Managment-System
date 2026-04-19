using System.ComponentModel.DataAnnotations;

namespace RestaurantManagementSystem.Models.ViewModels
{
    // ===== Dashboard =====
    public class DashboardViewModel
    {
        public int TotalOrders { get; set; }
        public int TotalCustomers { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TodayRevenue { get; set; }
        public int LowStockItems { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrdersToday { get; set; }
        public int TablesAvailable { get; set; }
        public int TablesOccupied { get; set; }
        public int TablesReserved { get; set; }
        public List<Order> RecentOrders { get; set; } = new();
        public List<Payment> RecentPayments { get; set; } = new();
        public List<MenuItem> LowStockMenuItems { get; set; } = new();
        public List<TopSellingItemData> TopSellingItems { get; set; } = new();
        public List<DailySalesChartData> DailySales { get; set; } = new();
    }

    // ===== Order =====
    public class OrderCreateViewModel
    {
        [Required]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        [Display(Name = "Table")]
        public int? TableId { get; set; }

        public List<OrderItemViewModel> Items { get; set; } = new();

        public List<Customer>? Customers { get; set; }
        public List<MenuItem>? MenuItems { get; set; }
        public List<Table>? Tables { get; set; }
    }

    public class OrderItemViewModel
    {
        [Required]
        [Display(Name = "Menu Item")]
        public int FoodId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } = 1;
    }

    public class OrderIndexViewModel
    {
        public List<Order> Orders { get; set; } = new();
        public string? SearchString { get; set; }
        public string? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 20;
    }

    // ===== Payment =====
    public class PaymentCreateViewModel
    {
        [Required]
        [Display(Name = "Order")]
        public int OrderId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = "Cash";

        public Order? Order { get; set; }
    }

    public class PaymentIndexViewModel
    {
        public List<Payment> Payments { get; set; } = new();
        public string? PaymentMethod { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    // ===== Reports =====
    public class ReportViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalSales { get; set; }
        public int TotalOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public List<Order> Orders { get; set; } = new();
        public List<CategorySalesData> CategorySales { get; set; } = new();
        public List<TopSellingItemData> TopSellingItems { get; set; } = new();
        public List<PaymentMethodSummaryData> PaymentMethodSummary { get; set; } = new();
        public List<DailySalesChartData> DailySales { get; set; } = new();
        public List<WaiterOrderData> WaiterPerformance { get; set; } = new();
    }

    public class CategorySalesData
    {
        public string Category { get; set; } = string.Empty;
        public decimal TotalSales { get; set; }
        public int TotalQuantity { get; set; }
    }

    public class TopSellingItemData
    {
        public string FoodName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class PaymentMethodSummaryData
    {
        public string Method { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class DailySalesChartData
    {
        public string Date { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int OrderCount { get; set; }
    }

    public class WaiterOrderData
    {
        public string WaiterName { get; set; } = string.Empty;
        public int OrderCount { get; set; }
        public decimal TotalValue { get; set; }
    }

    // ===== Reservation =====
    public class ReservationCreateViewModel
    {
        [Required]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        [Required]
        [Display(Name = "Table")]
        public int TableId { get; set; }

        [Required]
        [Display(Name = "Reservation Date")]
        [DataType(DataType.Date)]
        public DateTime ReservationDate { get; set; } = DateTime.Today.AddDays(1);

        [Required]
        [StringLength(20)]
        [Display(Name = "Time Slot")]
        public string TimeSlot { get; set; } = string.Empty;

        [Required]
        [Range(1, 20)]
        [Display(Name = "Guest Count")]
        public int GuestCount { get; set; } = 2;

        [StringLength(500)]
        public string? Notes { get; set; }

        public List<Customer>? Customers { get; set; }
        public List<Table>? Tables { get; set; }
    }
}
