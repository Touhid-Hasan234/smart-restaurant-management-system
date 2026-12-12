using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartRestaurentManagementSystem.Models;

public class Order
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string OrderNumber { get; set; } = string.Empty;

    [MaxLength(100)]
    public string CustomerName { get; set; } = "Walk-in Customer";

    public int? RestaurantTableId { get; set; }
    public RestaurantTable? RestaurantTable { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    [MaxLength(30)]
    public string Status { get; set; } = "Pending"; // Pending, Cooking, Served, Paid

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalAmount { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}