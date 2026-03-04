using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using BackupOnlBookStore.Models;
using BackupOnlBookStore.Models.Orders;

namespace BackupOnlBookStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // 🔹 Danh sách khách hàng
        public ActionResult Index()
        {
            var adminRoleId = db.Roles.FirstOrDefault(r => r.Name == "Admin").Id;
            var customers = db.Users
                .Where(u => !u.Roles.Any(r => r.RoleId == adminRoleId))
                .ToList();

            return View(customers);
        }

        // 🔹 Chi tiết khách hàng + lịch sử đơn hàng
        public ActionResult Details(string id)
        {
            if (id == null)
                return HttpNotFound();

            var customer = db.Users.FirstOrDefault(u => u.Id == id);
            if (customer == null)
                return HttpNotFound();

            var orders = db.Set<Order>()
                .Include(o => o.Items.Select(i => i.Book))
                .Where(o => o.UserId == id)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            ViewBag.Orders = orders;
            return View(customer);
        }

        // 🔹 Bật/Tắt tài khoản
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleStatus(string id)
        {
            var user = db.Users.Find(id);
            if (user == null)
                return HttpNotFound();

            user.LockoutEnabled = !user.LockoutEnabled;
            db.SaveChanges();

            TempData["success"] = $"Account status updated for {user.Email}.";
            return RedirectToAction("Index");
        }
    }
}
