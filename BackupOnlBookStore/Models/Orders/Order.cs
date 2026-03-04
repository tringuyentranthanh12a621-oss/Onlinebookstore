using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BackupOnlBookStore.Models.Orders
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        [Required] public string RecipientName { get; set; }
        [Required] public string Address { get; set; }
        [Required] public string Phone { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        [Column(TypeName = "money")] public decimal Total { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string CouponCode { get; set; }
        [Column(TypeName = "money")] public decimal DiscountAmount { get; set; }
        public virtual ICollection<OrderItem> Items { get; set; }
    }
    public enum OrderStatus { Pending, Processing, Shipped, Delivered, Cancelled }
}
