using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BackupOnlBookStore.Models;

namespace BackupOnlBookStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        public ActionResult Index()
        {
            var banners = db.Banners
                .Where(b => b.IsActive)
                .OrderBy(b => b.Id)
                .ToList();

            var categories = db.Categories
                .OrderBy(c => c.Name)
                .Take(6)
                .ToList();

            var books = db.Books
                .OrderByDescending(b => b.Id)
                .Take(6)
                .ToList();

            ViewBag.Banners = banners;
            ViewBag.Categories = categories;
            ViewBag.Books = books;
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}