using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BackupOnlBookStore.Models;
using Microsoft.AspNet.Identity;
using System.Data.Entity;

namespace BackupOnlBookStore.Controllers
{
    [Authorize(Roles = "Customer,Admin")]
    public class WishlistController : Controller
    {
        ApplicationDbContext db = new ApplicationDbContext();
        public ActionResult Index()
        {
            var uid = User.Identity.GetUserId();
            var items = db.Wishlist.Include(w => w.Book).Where(w => w.UserId == uid).ToList();
            return View(items);
        }
        [HttpPost]
        public ActionResult Add(int bookId)
        {
            var uid = User.Identity.GetUserId();
            if (!db.Wishlist.Any(w => w.UserId == uid && w.BookId == bookId))
            {
                db.Wishlist.Add(new WishlistItem { UserId = uid, BookId = bookId });
                db.SaveChanges();
            }
            return RedirectToAction("Details", "Books", new { id = bookId });
        }

        [HttpPost]
        public ActionResult Remove(int id)
        {
            var item = db.Wishlist.Find(id);
            var uid = User.Identity.GetUserId();
            if (item != null && item.UserId == uid) { db.Wishlist.Remove(item); db.SaveChanges(); }
            return RedirectToAction("Index");
        }
    }
}