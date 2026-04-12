using Microsoft.AspNetCore.Mvc;
using NBTBooks.Models;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace NBTBooks.Controllers
{
    public class HomeController : Controller
    {
        // 1. KẾT NỐI DATABASE (Giữ nguyên tên biến _db của ông)
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        // 2. TRANG CHỦ - Lấy dữ liệu Sách, Tác giả và Đánh giá
        public IActionResult Index()
        {
            // --- LOGIC CŨ: Lấy sách và phân loại ---
            var allBooks = _db.Books.Include(b => b.Author).ToList();

            ViewBag.FlashSale = allBooks.Where(b => b.Type == "FlashSale").ToList();
            ViewBag.BestSeller = allBooks.Where(b => b.Type == "BestSeller").ToList();
            ViewBag.NewRelease = allBooks.Where(b => b.Type == "NewRelease").ToList();

            // --- LOGIC CŨ: Lấy Tác giả tiêu biểu ---
            ViewBag.ProminentAuthors = _db.Authors
                                        .Where(a => a.ImageUrl != null)
                                        .Take(4)
                                        .ToList();

            // --- LOGIC MỚI: Lấy 3 Đánh giá gần đây nhất ---
            // Nạp thêm thông tin Sách (Book) và Người dùng (User) để hiện lên Card
            ViewBag.RecentReviews = _db.Reviews
                                        .Include(r => r.Book)
                                        .Include(r => r.User)
                                        .OrderByDescending(r => r.Id) // Lấy những cái mới nhất theo ID
                                        .Take(3)
                                        .ToList();

            return View();
        }

        // 3. TÌM KIẾM SẢN PHẨM (Giữ nguyên)
        [HttpGet]
        public IActionResult Search(string query)
        {
            if (string.IsNullOrEmpty(query)) return RedirectToAction("Index");

            var searchResult = _db.Books
                .Include(b => b.Author)
                .Where(b => b.Title.Contains(query))
                .ToList();

            ViewBag.Query = query;
            return View(searchResult);
        }

        // 4. GỢI Ý TÌM KIẾM (Giữ nguyên)
        [HttpGet]
        [HttpGet]
        public IActionResult GetSuggestions(string term)
        {
            if (string.IsNullOrEmpty(term)) return Json(new List<object>());

            // Dùng ToLower() để gõ "bạch" hay "Bạch" đều ra kết quả
            var query = term.ToLower();

            var suggestions = _db.Books
                .Where(b => b.Title != null && b.Title.ToLower().Contains(query))
                .Select(b => new {
                    Title = b.Title,
                    Price = b.Price.ToString("N0") + "₫",
                    Image = b.ImageUrl
                })
                .Take(5)
                .ToList();

            return Json(suggestions);
        }
    }
}