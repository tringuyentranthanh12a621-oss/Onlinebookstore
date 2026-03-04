using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using BackupOnlBookStore.Models.Books;

namespace BackupOnlBookStore.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required, StringLength(100)] public string Name { get; set; }
        [StringLength(120)] public string Slug { get; set; }
        public int? ParentId { get; set; }
        public virtual Category Parent { get; set; }
        public virtual ICollection<Category> Children { get; set; }
        public virtual ICollection<Book> Books { get; set; }
    }
}