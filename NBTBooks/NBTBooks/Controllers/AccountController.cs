using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization; // Thêm dòng này để dùng [Authorize]
using System.Security.Claims;
using NBTBooks.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace NBTBooks.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AccountController(ApplicationDbContext db)
        {
            _db = db;
        }

        // --- 1. TRANG THEO DÕI ĐƠN HÀNG (MỚI BỔ SUNG) ---
        [Authorize]
        public IActionResult Orders()
        {
            // Lấy Name từ Claim (trong ProcessLogin bạn lưu user.FullName vào đây)
            string currentUserName = HttpContext.User.Identity.Name;

            // Tìm đơn hàng khớp với tên người dùng
            var myOrders = _db.Orders
                               .Include(o => o.OrderItems)
                               .Where(o => o.UserName == currentUserName)
                               .OrderByDescending(o => o.OrderDate)
                               .ToList();

            return View(myOrders);
        }

        // --- 2. ĐĂNG NHẬP (GIỮ NGUYÊN) ---
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> ProcessLogin(string username, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.FullName),
                    new Claim(ClaimTypes.NameIdentifier, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
            return View("Login");
        }

        // --- 3. ĐĂNG KÝ (GIỮ NGUYÊN) ---
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult ProcessRegister(User newUser)
        {
            if (_db.Users.Any(u => u.Username == newUser.Username))
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại!";
                return View("Register");
            }

            newUser.Role = "User";
            _db.Users.Add(newUser);
            _db.SaveChanges();

            return RedirectToAction("Login");
        }

        // --- 4. ĐĂNG XUẤT (GIỮ NGUYÊN) ---
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
        // --- 5. XEM CHI TIẾT ĐƠN HÀNG (MỚI BỔ SUNG) ---
        [Authorize]
        public IActionResult OrderDetail(int id)
        {
            // Lấy tên người dùng đang đăng nhập để bảo mật (tránh việc khách xem trộm đơn người khác)
            string currentUserName = HttpContext.User.Identity.Name;

            var order = _db.Orders
                           .Include(o => o.OrderItems)
                           .FirstOrDefault(o => o.Id == id && o.UserName == currentUserName);

            if (order == null)
            {
                return NotFound(); // Không tìm thấy đơn hoặc không phải đơn của khách này
            }

            return View(order);
        }
    }
}
