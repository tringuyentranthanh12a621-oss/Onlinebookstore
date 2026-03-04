using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BackupOnlBookStore.Models;
using Microsoft.AspNet.Identity;

namespace BackupOnlBookStore.Controllers
{
    [Authorize(Roles = "Customer,Admin")]
    public class ReviewsController : Controller
    {
        ApplicationDbContext db = new ApplicationDbContext();

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(int bookId, int rating, string comment)
        {
            var uid = User.Identity.GetUserId();
            var review = new Review { BookId = bookId, UserId = uid, Rating = rating, Comment = comment };
            db.Reviews.Add(review);
            db.SaveChanges();
            return RedirectToAction("Details", "Books", new { id = bookId });
        }
    }
}