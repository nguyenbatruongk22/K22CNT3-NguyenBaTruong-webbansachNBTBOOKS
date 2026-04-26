using Microsoft.AspNetCore.Mvc;
using NBTBooks.Models;
using System.Text.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace NBTBooks.Controllers
{
    public class CartController : Controller
    {
        // 1. KẾT NỐI DATABASE
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 2. DỮ LIỆU MẪU (GIỮ NGUYÊN)
        private static List<Book> _books = new List<Book> {
            new Book { Id = 1, Title = "Bạch Dạ Hành", Price = 559200, ImageUrl = "/images/books/bachdahanh.webp" },
            new Book { Id = 2, Title = "Thị Trấn Ma Cà Rồng", Price = 398400, ImageUrl = "/images/books/salem.png" },
            new Book { Id = 3, Title = "Thế hệ lo âu", Price = 398400, ImageUrl = "/images/books/theheloau.jpg" },
            new Book { Id = 4, Title = "Rồng Ngầm Thành Trường An", Price = 398400, ImageUrl = "/images/books/rongngam.png" },
            new Book { Id = 5, Title = "Nhà Giả Kim", Price = 398400, ImageUrl = "/images/books/nhagiakim.webp" },
            new Book { Id = 6, Title = "Hội chứng E", Price = 203150, ImageUrl = "/images/books/hoi-chung-e-new-01.webp" },
            new Book { Id = 7, Title = "Thị Kiến", Price = 203150, ImageUrl = "/images/books/theshining.webp" },
            new Book { Id = 8, Title = "Thú Tội", Price = 559200, ImageUrl = "/images/books/thutoi01.webp" },
            new Book { Id = 9, Title = "Khu vườn dối trá", Price = 398400, ImageUrl = "/images/books/khuvuon.webp" },
            new Book { Id = 10, Title = "Những kẻ ngược đời", Price = 604500, ImageUrl = "/images/books/nhungkenguocdoi.png" },
            new Book { Id = 11, Title = "Rập Rờn Cánh Hạc", Price = 692000, ImageUrl = "/images/books/rapron.webp" },
            new Book { Id = 12, Title = "Sách Mật Ngữ Tinh Thế", Price = 215100, ImageUrl = "/images/books/matngu.jpg" },
            new Book { Id = 13, Title = "Tình yêu bọ xít", Price = 186000, ImageUrl = "/images/books/tinh-yeu-bo-xit-400-x-400-px.webp" },
            new Book { Id = 14, Title = "Sách AI Thực Chiến", Price = 212000, ImageUrl = "/images/books/AIthucchien.jpg" },
            new Book { Id = 15, Title = "Sách NVIDIA", Price = 211650, ImageUrl = "/images/books/nvdia.jpg" }
        };

        // 3. TRANG GIỎ HÀNG
        public IActionResult Index()
        {
            var cart = GetCartItems();
            return View(cart);
        }

        // 4. THÊM VÀO GIỎ (ĐÃ BỔ SUNG LƯU DATABASE)
        public IActionResult AddToCart(int id)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(x => x.Book.Id == id);
            string bookTitle = "";

            if (item != null)
            {
                item.Quantity++;
                bookTitle = item.Book.Title;
            }
            else
            {
                var book = _books.FirstOrDefault(b => b.Id == id);
                if (book != null)
                {
                    cart.Add(new CartItem { Book = book, Quantity = 1 });
                    bookTitle = book.Title;
                }
            }

            // --- LƯU VÀO BẢNG CARTITEMS TRONG SQL ---
            try
            {
                // Kiểm tra xem sách này đã có trong DB của User này chưa (nếu đã đăng nhập)
                // Lưu ý: Nếu chưa đăng nhập, UserId có thể để null hoặc lưu theo SessionId tùy bạn
                var dbItem = _context.CartItems.FirstOrDefault(c => c.BookId == id);

                if (dbItem != null)
                {
                    dbItem.Quantity++;
                }
                else
                {
                    _context.CartItems.Add(new CartItem
                    {
                        BookId = id,
                        Quantity = 1
                        // UserId = ... (Bổ sung nếu bạn có hệ thống Login)
                    });
                }
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                // Ghi log lỗi nếu cần, nhưng không chặn luồng chạy của Web
            }

            if (!string.IsNullOrEmpty(bookTitle))
            {
                TempData["SuccessMessage"] = $"Đã thêm '{bookTitle}' vào giỏ hàng!";
            }

            SaveCart(cart);
            return RedirectToAction("Index", "Home");
        }

        // 5. CẬP NHẬT SỐ LƯỢNG
        public IActionResult UpdateQuantity(int id, int change)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(x => x.Book.Id == id);

            if (item != null)
            {
                item.Quantity += change;
                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                    // Xóa trong DB
                    var dbItem = _context.CartItems.FirstOrDefault(c => c.BookId == id);
                    if (dbItem != null) _context.CartItems.Remove(dbItem);
                }
                else
                {
                    // Cập nhật trong DB
                    var dbItem = _context.CartItems.FirstOrDefault(c => c.BookId == id);
                    if (dbItem != null) dbItem.Quantity = item.Quantity;
                }
                _context.SaveChanges();
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        // 6. XÓA KHỎI GIỎ
        public IActionResult Remove(int id)
        {
            var cart = GetCartItems();
            cart.RemoveAll(x => x.Book.Id == id);

            // Xóa trong DB
            var dbItem = _context.CartItems.FirstOrDefault(c => c.BookId == id);
            if (dbItem != null)
            {
                _context.CartItems.Remove(dbItem);
                _context.SaveChanges();
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        // 7. TRANG THANH TOÁN (GET)
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCartItems();
            if (cart.Count == 0) return RedirectToAction("Index");

            ViewBag.Total = cart.Sum(x => x.Book.Price * x.Quantity);
            return View();
        }

        // 8. XỬ LÝ ĐẶT HÀNG (LƯU VÀO ORDERS VÀ ORDERITEMS)
        [HttpPost]
        public IActionResult ProcessCheckout(string fullName, string phone, string address, string paymentMethod)
        {
            var cart = GetCartItems();
            if (cart.Count == 0) return RedirectToAction("Index");

            var total = cart.Sum(x => x.Book.Price * x.Quantity);

            try
            {
                var order = new Order
                {
                    UserName = User.Identity.IsAuthenticated ? User.Identity.Name : "Guest",
                    FullName = fullName,
                    Phone = phone,
                    Address = address,
                    TotalAmount = (int)total,
                    OrderDate = DateTime.Now,
                    Status = "Chờ xác nhận"
                };

                _context.Orders.Add(order);
                _context.SaveChanges();

                foreach (var item in cart)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        BookId = item.Book.Id,
                        Title = item.Book.Title,
                        Price = (int)item.Book.Price,
                        Quantity = item.Quantity
                    };
                    _context.OrderItems.Add(orderItem);
                }

                // XÓA GIỎ HÀNG TRONG DB SAU KHI ĐẶT HÀNG THÀNH CÔNG
                var dbCartItems = _context.CartItems.ToList();
                _context.CartItems.RemoveRange(dbCartItems);

                _context.SaveChanges();
            }
            catch (Exception) { }

            ViewBag.FullName = fullName;
            ViewBag.Total = total;
            ViewBag.Phone = phone;

            if (paymentMethod == "Online")
            {
                string nganHang = "MB";
                string stk = "0987654321";
                string noiDung = Uri.EscapeDataString($"NBTBooks {phone}");
                ViewBag.QRUrl = $"https://img.vietqr.io/image/{nganHang}-{stk}-compact.png?amount={total}&addInfo={noiDung}";

                HttpContext.Session.Remove("Cart");
                return View("PaymentQR");
            }

            HttpContext.Session.Remove("Cart");
            return View("Success");
        }

        // --- HÀM PHỤ TRỢ (HELPER) ---
        private List<CartItem> GetCartItems()
        {
            var data = HttpContext.Session.GetString("Cart");
            return data == null ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(data) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
        }
    }
}