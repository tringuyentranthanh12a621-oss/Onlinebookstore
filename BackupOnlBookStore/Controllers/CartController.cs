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
    public class CartController : Controller
    {
        ApplicationDbContext db = new ApplicationDbContext();
        private string GetSessionId()
        {
            var sid = (string)Session["SID"];
            if (sid == null) { sid = Guid.NewGuid().ToString(); Session["SID"] = sid; }
            return sid;
        }
        public ActionResult Index()
        {
            var uid = User.Identity.IsAuthenticated ? User.Identity.GetUserId() : null;
            var sid = GetSessionId();

            var items = db.CartItems.Include(c => c.Book)
                .Where(c => (uid != null && c.UserId == uid) || (uid == null && c.SessionId == sid))
                .ToList();
            return View(items);
        }

        [HttpPost]
        public ActionResult Add(int bookId, int qty = 1)
        {
            var uid = User.Identity.IsAuthenticated ? User.Identity.GetUserId() : null;
            var sid = GetSessionId();

            var item = db.CartItems.FirstOrDefault(c => c.BookId == bookId &&
                         ((uid != null && c.UserId == uid) || (uid == null && c.SessionId == sid)));
            if (item == null)
            {
                item = new CartItem { BookId = bookId, Quantity = qty, UserId = uid, SessionId = uid == null ? sid : null };
                db.CartItems.Add(item);
            }
            else item.Quantity += qty;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult UpdateQty(int id, int qty)
        {
            var item = db.CartItems.Find(id);
            if (item != null) { item.Quantity = qty; db.SaveChanges(); }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Remove(int id)
        {
            var item = db.CartItems.Find(id);
            if (item != null) { db.CartItems.Remove(item); db.SaveChanges(); }
            return RedirectToAction("Index");
        }
    }
}