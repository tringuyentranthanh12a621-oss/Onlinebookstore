using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BackupOnlBookStore.Models.Orders;
using BackupOnlBookStore.Models;
using Microsoft.AspNet.Identity;
using System.Data.Entity;
using Rotativa;
using Rotativa.AspNetCore;


namespace BackupOnlBookStore.Controllers
{
    [Authorize(Roles = "Customer,Admin")]
    public class CheckoutController : Controller
    {
        ApplicationDbContext db = new ApplicationDbContext();
        public ActionResult Address() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Address(string recipientName, string address, string phone, string couponCode)
        {
            TempData["RecipientName"] = recipientName;
            TempData["Address"] = address;
            TempData["Phone"] = phone;
            TempData["CouponCode"] = couponCode;
            return RedirectToAction("Payment");
        }
        public ActionResult Payment() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult PlaceOrder()
        {
            var uid = User.Identity.GetUserId();
            var items = db.CartItems.Include(c => c.Book).Where(c => c.UserId == uid).ToList();
            if (!items.Any()) return RedirectToAction("Index", "Cart");

            decimal subtotal = items.Sum(i => i.Book.Price * i.Quantity);
            decimal discount = 0m;
            var code = (string)TempData["CouponCode"];
            if (!string.IsNullOrWhiteSpace(code))
            {
                var cpn = db.DiscountCoupons.FirstOrDefault(c => c.Code == code && c.IsActive &&
                        (!c.ValidFrom.HasValue || c.ValidFrom <= DateTime.UtcNow) &&
                        (!c.ValidTo.HasValue || c.ValidTo >= DateTime.UtcNow));
                if (cpn != null) discount = cpn.IsPercentage ? subtotal * (cpn.Amount / 100m) : cpn.Amount;
            }
            var total = Math.Max(0, subtotal - discount);

            var order = new Order
            {
                UserId = uid,
                RecipientName = (string)TempData["RecipientName"],
                Address = (string)TempData["Address"],
                Phone = (string)TempData["Phone"],
                CouponCode = code,
                DiscountAmount = discount,
                Total = total,
                Status = OrderStatus.Processing
            };
            order.Items = items.Select(i => new OrderItem
            {
                BookId = i.BookId,
                UnitPrice = i.Book.Price,
                Quantity = i.Quantity
            }).ToList();
            foreach (var i in items)
            {
                i.Book.Stock -= i.Quantity;
                if (i.Book.Stock < 0) { ModelState.AddModelError("", "Out of stock"); return RedirectToAction("Index", "Cart"); }
            }
            db.Orders.Add(order);
            db.CartItems.RemoveRange(items);
            db.SaveChanges();
            return RedirectToAction("Success", new { id = order.Id });
        }
        public ActionResult Success(int id)
        {
            var order = db.Orders.Include(o => o.Items.Select(oi => oi.Book)).FirstOrDefault(o => o.Id == id);
            return View(order);
        }
        public ActionResult InvoicePdf(int id)
        {
            var order = db.Orders.Include(o => o.Items.Select(oi => oi.Book)).FirstOrDefault(o => o.Id == id);
            if (order == null) return HttpNotFound();
            return new Rotativa.ViewAsPdf("Invoice", order) { FileName = $"Invoice_{id}.pdf" };
        }
        [HttpPost]
        public ActionResult RequestCancel(int id)
        {
            var uid = User.Identity.GetUserId();
            var order = db.Orders.FirstOrDefault(o => o.Id == id && o.UserId == uid);
            if (order == null) return HttpNotFound();
            order.Status = OrderStatus.Pending;
            db.SaveChanges();
            return RedirectToAction("Details", "Orders", new { id });
        }
    }
}