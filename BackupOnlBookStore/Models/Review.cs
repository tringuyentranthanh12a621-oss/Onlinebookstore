using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using BackupOnlBookStore.Models.Books;

namespace BackupOnlBookStore.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string UserId { get; set; }
        [Range(1, 5)] public int Rating { get; set; }
        [StringLength(1000)] public string Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual Book Book { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}