using System.ComponentModel.DataAnnotations;

namespace RestaurantManagementSystem.Models
{
    public class Table
    {
        [Key]
        public int TableId { get; set; }

        [Required]
        [Display(Name = "Table Number")]
        public int TableNumber { get; set; }

        [Required]
        [Range(1, 20, ErrorMessage = "Capacity must be between 1 and 20")]
        public int Capacity { get; set; }

        [Required]
        [StringLength(50)]
        public string Location { get; set; } = "Indoor";

        [Required]
        public TableStatus Status { get; set; } = TableStatus.Available;

        // Navigation properties
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
