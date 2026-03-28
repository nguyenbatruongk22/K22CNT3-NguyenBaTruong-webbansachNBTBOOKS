using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using NBTBooks.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace NBTBooks.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext db) { _db = db; }

        // --- 1. BÁO CÁO DASHBOARD ---
        public IActionResult Dashboard()
        {
            ViewBag.TotalOrders = _db.Orders.Count();
            // Chỉ tính doanh thu từ các đơn có trạng thái "Thành công"
            ViewBag.TotalRevenue = _db.Orders.Where(o => o.Status == "Thành công").Sum(o => o.TotalAmount);
            ViewBag.RecentOrders = _db.Orders.OrderByDescending(o => o.OrderDate).Take(5).ToList();
            return View();
        }

        // --- 2. TRANG BIỂU ĐỒ DOANH THU (MỚI BỔ SUNG) ---
        // Hàm này chuẩn bị dữ liệu cho Chart.js
        public IActionResult RevenueReport()
        {
            var last30Days = DateTime.Now.Date.AddDays(-29);

            // 1. Lấy dữ liệu thô từ Database về trước (.ToList() để thực thi câu lệnh SQL)
            var rawData = _db.Orders
                .Where(o => o.Status == "Thành công" && o.OrderDate >= last30Days)
                .Select(o => new { o.OrderDate, o.TotalAmount })
                .ToList(); // <--- Chỗ này cực kỳ quan trọng, nó sẽ lấy dữ liệu về RAM

            // 2. Bây giờ mới xử lý GroupBy và định dạng ngày tháng trên RAM (LINQ to Objects)
            var reportData = rawData
                .GroupBy(o => o.OrderDate.Value.Date)
                .Select(g => new
                {
                    Date = g.Key.ToString("dd/MM"),
                    Amount = g.Sum(o => o.TotalAmount ?? 0)
                })
                .OrderBy(x => x.Date)
                .ToList();

            ViewBag.ChartLabels = reportData.Select(x => x.Date).ToList();
            ViewBag.ChartValues = reportData.Select(x => x.Amount).ToList();

            return View();
        }

        // --- 3. QUẢN LÝ ĐƠN HÀNG ---

        public IActionResult Orders(string? status)
        {
            var query = _db.Orders.Include(o => o.OrderItems).AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.Status == status);
                ViewBag.FilterStatus = status;
            }

            var orders = query.OrderByDescending(o => o.OrderDate).ToList();
            return View(orders);
        }

        [HttpPost]
        public IActionResult UpdateOrderStatus(int orderId, string status)
        {
            var order = _db.Orders.Find(orderId);
            if (order != null)
            {
                order.Status = status;
                _db.SaveChanges();
            }
            return RedirectToAction("Orders");
        }

        public IActionResult OrderDetail(int id)
        {
            var order = _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.Id == id);

            if (order == null) return NotFound();
            return View(order);
        }

        public IActionResult ApproveOrder(int id)
        {
            var order = _db.Orders.Find(id);
            if (order != null)
            {
                order.Status = "Thành công";
                _db.SaveChanges();
            }
            return RedirectToAction("Orders");
        }

        public IActionResult DeleteOrder(int id)
        {
            var order = _db.Orders.Include(o => o.OrderItems).FirstOrDefault(o => o.Id == id);
            if (order != null)
            {
                _db.OrderItems.RemoveRange(order.OrderItems);
                _db.Orders.Remove(order);
                _db.SaveChanges();
            }
            return RedirectToAction("Orders");
        }

        // --- 4. QUẢN LÝ SẢN PHẨM ---
        public IActionResult Products() => View(_db.Books.ToList());

        public IActionResult CreateProduct() => View();

        [HttpPost]
        public IActionResult CreateProduct(Book book)
        {
            try
            {
                if (string.IsNullOrEmpty(book.Description)) book.Description = "";
                if (string.IsNullOrEmpty(book.Category)) book.Category = "General";

                _db.Books.Add(book);
                _db.SaveChanges();
                return RedirectToAction("Products");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi lưu Database: " + ex.Message);
                return View(book);
            }
        }

        public IActionResult EditProduct(int id) => View(_db.Books.Find(id));

        [HttpPost]
        public IActionResult EditProduct(Book book)
        {
            _db.Entry(book).State = EntityState.Modified;
            _db.SaveChanges();
            return RedirectToAction("Products");
        }

        public IActionResult DeleteProduct(int id)
        {
            var book = _db.Books.Find(id);
            if (book != null) _db.Books.Remove(book);
            _db.SaveChanges();
            return RedirectToAction("Products");
        }
    }
}