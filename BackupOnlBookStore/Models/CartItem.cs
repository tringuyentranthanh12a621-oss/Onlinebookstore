using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using BackupOnlBookStore.Models.Books;

namespace BackupOnlBookStore.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public string UserId { get; set; }     
        public string SessionId { get; set; }  
        public int BookId { get; set; }
        [Range(1, 999)] public int Quantity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual Book Book { get; set; }
    }
}