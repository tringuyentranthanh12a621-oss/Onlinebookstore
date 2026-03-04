using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BackupOnlBookStore.Models.Books;

namespace BackupOnlBookStore.Models
{
    public class WishlistItem
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int BookId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual ApplicationUser User { get; set; }
        public virtual Book Book { get; set; }
    }
}