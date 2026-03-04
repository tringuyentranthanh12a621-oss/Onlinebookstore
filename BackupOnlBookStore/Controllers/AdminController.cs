using System.Linq;
using System.Web.Mvc;
using BackupOnlBookStore.Models;
using System.Data.Entity;
using System;
using BackupOnlBookStore.Models.Books;
using System.Globalization;
using System.IO;
using System.Web;
using CsvHelper;

namespace BackupOnlBookStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        public ActionResult Index()
        {
            ViewBag.TotalBooks = db.Books.Count();
            ViewBag.TotalOrders = db.Orders.Count();
            ViewBag.TotalCustomers = db.Users.Count(u => !u.Roles.Any(r => r.RoleId == "Admin"));

            // 💡 Tổng doanh thu tính từ OrderItem
            ViewBag.TotalRevenue = db.OrderItems
                .Include(oi => oi.Book)
                .Sum(oi => (decimal?)oi.Quantity * oi.Book.Price) ?? 0;
            var monthlyRevenue = db.OrderItems
                .Include(o => o.Order)
                .Include(o => o.Book)
                .Where(o => o.Order.CreatedAt.Year == DateTime.Now.Year)
                .GroupBy(o => o.Order.CreatedAt.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Revenue = g.Sum(x => x.Quantity * x.Book.Price)
                })
                .ToList();

            ViewBag.MonthlyRevenueLabels = string.Join(",", monthlyRevenue.Select(x => $"'{new DateTime(2025, x.Month, 1):MMM}'"));
            ViewBag.MonthlyRevenueData = string.Join(",", monthlyRevenue.Select(x => x.Revenue));

            return View();
        }
        public ActionResult Reports()
        {
            var topBooks = db.Books
                .Include(b => b.Category)
                .Include(b => b.Images)
                .Include(b => b.OrderItems)
                .OrderByDescending(b => b.OrderItems.Sum(oi => (int?)oi.Quantity) ?? 0)
                .Take(5)
                .ToList();

            var totalRevenue = db.OrderItems
                .Include(oi => oi.Book)
                .Sum(oi => (decimal?)oi.Quantity * oi.Book.Price) ?? 0;

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.TopBooks = topBooks;

            return View();
        }
        public ActionResult Inventory()
        {
            var books = db.Books.Include(b => b.Category).ToList();

            // Thống kê tồn kho theo thể loại
            var stockByCategory = books
                .GroupBy(b => b.Category != null ? b.Category.Name : "Uncategorized")
                .Select(g => new { Category = g.Key, TotalStock = g.Sum(b => b.Stock) })
                .ToList();

            ViewBag.StockLabels = string.Join(",", stockByCategory.Select(x => $"'{x.Category}'"));
            ViewBag.StockData = string.Join(",", stockByCategory.Select(x => x.TotalStock));

            return View(books);
        }

        // GET: Admin/CreateBook
        public ActionResult CreateBook()
        {
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateBook(Book book, HttpPostedFileBase coverFile)
        {
            if (ModelState.IsValid)
            {
                if (coverFile != null && coverFile.ContentLength > 0)
                {
                    string fileName = System.IO.Path.GetFileName(coverFile.FileName);
                    string path = Server.MapPath("~/Resources/Uploads/" + fileName);
                    coverFile.SaveAs(path);
                    book.CoverImageUrl = "~/Resources/Uploads/" + fileName;
                }
                db.Books.Add(book);
                db.SaveChanges();
                TempData["Success"] = "Book added successfully!";
                return RedirectToAction("Inventory");
            }
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name", book.CategoryId);
            return View(book);
        }

        // GET: Admin/EditBook
        public ActionResult EditBook(int id)
        {
            var book = db.Books.Find(id);
            if (book == null) return HttpNotFound();
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name", book.CategoryId);
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditBook(Book book, HttpPostedFileBase coverFile)
        {
            if (ModelState.IsValid)
            {
                var dbBook = db.Books.Find(book.Id);
                if (dbBook == null) return HttpNotFound();

                dbBook.Title = book.Title;
                dbBook.Author = book.Author;
                dbBook.Genre = book.Genre;
                dbBook.Price = book.Price;
                dbBook.Stock = book.Stock;
                dbBook.Description = book.Description;
                dbBook.Publisher = book.Publisher;
                dbBook.PublicationDate = book.PublicationDate;
                dbBook.CategoryId = book.CategoryId;

                if (coverFile != null && coverFile.ContentLength > 0)
                {
                    string fileName = System.IO.Path.GetFileName(coverFile.FileName);
                    string path = Server.MapPath("~/Resources/Uploads/" + fileName);
                    coverFile.SaveAs(path);
                    dbBook.CoverImageUrl = "~/Resources/Uploads/" + fileName;
                }

                db.Entry(dbBook).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Book updated successfully!";
                return RedirectToAction("Inventory");
            }
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name", book.CategoryId);
            return View(book);
        }

        // GET: Admin/DeleteBook
        public ActionResult DeleteBook(int id)
        {
            var book = db.Books.Find(id);
            if (book == null) return HttpNotFound();
            return View(book);
        }

        [HttpPost, ActionName("DeleteBook")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteBookConfirmed(int id)
        {
            var book = db.Books.Find(id);
            if (book != null)
            {
                db.Books.Remove(book);
                db.SaveChanges();
                TempData["Success"] = "Book deleted!";
            }
            return RedirectToAction("Inventory");
        }
    }
}
