using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using BackupOnlBookStore.Models;
using BackupOnlBookStore.Models.Orders;

namespace BackupOnlBookStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/Orders
        public ActionResult Index(string status)
        {
            var orders = db.Orders.Include(o => o.Items.Select(i => i.Book)).ToList();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse(status, out OrderStatus filter))
            {
                orders = orders.Where(o => o.Status == filter).ToList();
            }

            ViewBag.StatusList = Enum.GetValues(typeof(OrderStatus));
            return View(orders);
        }

        // GET: Admin/Orders/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var order = db.Orders.Include(o => o.Items.Select(i => i.Book)).FirstOrDefault(o => o.Id == id);
            if (order == null) return HttpNotFound();

            return View(order);
        }

        // POST: Admin/Orders/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int id, OrderStatus newStatus)
        {
            var order = db.Orders.Find(id);
            if (order == null) return HttpNotFound();

            order.Status = newStatus;
            db.Entry(order).State = EntityState.Modified;
            db.SaveChanges();

            TempData["Message"] = "Order status updated successfully.";
            return RedirectToAction("Details", new { id });
        }

        // POST: Admin/Orders/Refund/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Refund(int id)
        {
            var order = db.Orders.Find(id);
            if (order == null) return HttpNotFound();

            if (order.Status != OrderStatus.Delivered && order.Status != OrderStatus.Cancelled)
            {
                TempData["Error"] = "Only delivered or cancelled orders can be refunded.";
                return RedirectToAction("Details", new { id });
            }

            // Logic xử lý hoàn tiền (giả lập)
            order.Status = OrderStatus.Cancelled;
            db.SaveChanges();

            TempData["Message"] = $"Refund processed for Order #{order.Id}.";
            return RedirectToAction("Details", new { id });
        }
    }
}
