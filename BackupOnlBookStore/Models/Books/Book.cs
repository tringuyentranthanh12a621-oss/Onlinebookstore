using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using BackupOnlBookStore.Models.Orders;

namespace BackupOnlBookStore.Models.Books
{
    public class Book
    {
        public int Id { get; set; }
        [Required, StringLength(200)] public string Title { get; set; }
        [StringLength(100)] public string Author { get; set; }
        [StringLength(20)] public string ISBN { get; set; }
        [StringLength(100)] public string Publisher { get; set; }
        public DateTime? PublicationDate { get; set; }
        [StringLength(50)] public string Genre { get; set; }
        [DataType(DataType.MultilineText)] public string Description { get; set; }
        [Column(TypeName = "money")] public decimal Price { get; set; }
        public string CoverImageUrl { get; set; }
        public int? CategoryId { get; set; }
        public virtual Category Category { get; set; }

        // Stock
        public int Stock { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation
        public virtual ICollection<BookImage> Images { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}