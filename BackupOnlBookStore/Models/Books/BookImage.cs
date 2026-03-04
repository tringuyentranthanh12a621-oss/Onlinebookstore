using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BackupOnlBookStore.Models.Books
{
    public class BookImage
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string ImageUrl { get; set; }
        public virtual Book Book { get; set; }
    }
}