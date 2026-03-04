using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using BackupOnlBookStore.Models;
using BackupOnlBookStore.Models.Books;
using System.IO;
using System.Net;

namespace BackupOnlBookStore.Controllers
{
    [Authorize]
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        [Authorize(Roles = "Admin")]
        public ActionResult AdminIndex()
        {
            var books = db.Books.Include(b => b.Category).ToList();
            return View("AdminIndex", books);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name");
            return View();
        }

        [HttpPost, Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Book book, HttpPostedFileBase coverFile)
        {
            if (ModelState.IsValid)
            {
                // Nếu có file ảnh upload
                if (coverFile != null && coverFile.ContentLength > 0)
                {
                    try
                    {
                        // 🔹 Tạo thư mục nếu chưa có
                        string uploadDir = Server.MapPath("~/Resources/images/books/");
                        if (!Directory.Exists(uploadDir))
                            Directory.CreateDirectory(uploadDir);

                        // 🔹 Làm sạch tên file (bỏ dấu, bỏ khoảng trắng)
                        string fileName = Path.GetFileNameWithoutExtension(coverFile.FileName);
                        string ext = Path.GetExtension(coverFile.FileName);
                        string safeFileName = RemoveVietnameseSigns(fileName).Replace(" ", "_") + ext;

                        // 🔹 Lưu file
                        string fullPath = Path.Combine(uploadDir, safeFileName);
                        coverFile.SaveAs(fullPath);

                        // 🔹 Gán đường dẫn hiển thị
                        book.CoverImageUrl = "/Resources/images/books/" + safeFileName;
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", "Error saving image: " + ex.Message);
                        ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name", book.CategoryId);
                        return View(book);
                    }
                }

                db.Books.Add(book);
                db.SaveChanges();
                TempData["success"] = "✅ Book added successfully!";
                return RedirectToAction("Inventory", "Admin");
            }

            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name", book.CategoryId);
            return View(book);
        }


        // GET: Books/Delete/5
        [Authorize(Roles = "Admin")]
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var book = db.Books.Find(id);
            if (book == null) return HttpNotFound();
            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult DeleteConfirmed(int id)
        {
            var book = db.Books.Find(id);
            if (book == null) return HttpNotFound();

            db.Books.Remove(book);
            db.SaveChanges();
            TempData["success"] = "Book deleted successfully!";
            return RedirectToAction("Inventory", "Admin");
        }


        [AllowAnonymous]
        public ActionResult Index(string q, string genre, int? categoryId, int page = 1, int pageSize = 12, decimal? minPrice = null, decimal? maxPrice = null, int? year = null)
        {
            var books = db.Books.Include(b => b.Category).Where(b => b.IsActive);

            if (!string.IsNullOrEmpty(q))
                books = books.Where(b => b.Title.Contains(q) || b.Author.Contains(q) || b.ISBN.Contains(q));

            if (!string.IsNullOrEmpty(genre)) books = books.Where(b => b.Genre == genre);
            if (categoryId.HasValue) books = books.Where(b => b.CategoryId == categoryId);
            if (minPrice.HasValue) books = books.Where(b => b.Price >= minPrice.Value);
            if (maxPrice.HasValue) books = books.Where(b => b.Price <= maxPrice.Value);
            if (year.HasValue) books = books.Where(b => b.PublicationDate.HasValue && b.PublicationDate.Value.Year == year.Value);

            var total = books.Count();
            var data = books.OrderBy(b => b.Title).Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            return View(data);
        }

        [AllowAnonymous]
        public ActionResult Details(int id)
        {
            var book = db.Books
                .Include(b => b.Images)
                .Include(b => b.Reviews.Select(r => r.User))
                .FirstOrDefault(b => b.Id == id && b.IsActive);
            if (book == null) return HttpNotFound();
            return View(book);
        }

        [AllowAnonymous]
        public JsonResult Autocomplete(string term)
        {
            var result = db.Books
                .Where(b => b.Title.Contains(term))
                .OrderBy(b => b.Title)
                .Take(10)
                .Select(b => new { label = b.Title, value = b.Id })
                .ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
    
    /// <summary>
/// Bỏ dấu tiếng Việt để tránh lỗi đường dẫn file
/// </summary>
private string RemoveVietnameseSigns(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            string[] signs = new string[]
            {
        "aAeEoOuUiIdDyY",
        "áàạảãâấầậẩẫăắằặẳẵ",
        "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
        "éèẹẻẽêếềệểễ",
        "ÉÈẸẺẼÊẾỀỆỂỄ",
        "óòọỏõôốồộổỗơớờợởỡ",
        "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
        "úùụủũưứừựửữ",
        "ÚÙỤỦŨƯỨỪỰỬỮ",
        "íìịỉĩ",
        "ÍÌỊỈĨ",
        "đ",
        "Đ",
        "ýỳỵỷỹ",
        "ÝỲỴỶỸ"
            };
            for (int i = 1; i < signs.Length; i++)
                for (int j = 0; j < signs[i].Length; j++)
                    text = text.Replace(signs[i][j], signs[0][i - 1]);
            return text;
        }

    }
}

