using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagementSystem.Models
{
    public class MenuItem
    {
        [Key]
        public int FoodId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Food Name")]
        public string FoodName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Price")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Required]
        [Display(Name = "Quantity Available")]
        [Range(0, int.MaxValue)]
        public int QuantityAvailable { get; set; }

        [Required]
        public MenuItemStatus Status { get; set; } = MenuItemStatus.Available;

        [StringLength(500)]
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [StringLength(500)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Low Stock Threshold")]
        [Range(1, 100)]
        public int LowStockThreshold { get; set; } = 10;

        // Navigation properties
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
