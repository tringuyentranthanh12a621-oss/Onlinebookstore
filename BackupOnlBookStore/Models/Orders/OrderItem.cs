using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using BackupOnlBookStore.Models.Books;

namespace BackupOnlBookStore.Models.Orders
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int BookId { get; set; }
        [Column(TypeName = "money")] public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public virtual Book Book { get; set; }
        public virtual Order Order { get; set; }
    }
}