using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NBTBooks.Models;
// Đảm bảo namespace Data dưới đây khớp với project của ông (ví dụ NBTBooks.Models hoặc NBTBooks.Data)
using NBTBooks.Models;

namespace NBTBooks.Controllers
{
    public class BookController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. TRANG DANH SÁCH SÁCH (Có lọc theo Danh mục)
        public async Task<IActionResult> Index(int? categoryId, string? searchString)
        {
            // Tui thêm Include để lấy dữ liệu từ bảng CategoryData và Author mới
            var books = _context.Books
                .Include(b => b.CategoryData)
                .Include(b => b.Author)
                .AsQueryable();

            // Lọc theo Danh mục
            if (categoryId.HasValue)
            {
                books = books.Where(b => b.CategoryId == categoryId);
                var catName = _context.Categories.Find(categoryId)?.Name;
                ViewData["Title"] = "Danh mục: " + catName;
            }
            else
            {
                ViewData["Title"] = "Tất cả sách";
            }

            // Lọc theo tìm kiếm
            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(b => b.Title!.Contains(searchString));
            }

            return View(await books.ToListAsync());
        }

        // 2. CHI TIẾT SÁCH
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            // Load thêm Author và Reviews để trang chi tiết đầy đủ thông tin
            var book = await _context.Books
                .Include(b => b.CategoryData)
                .Include(b => b.Author)
                .Include(b => b.Reviews)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (book == null) return NotFound();

            return View(book);
        }

        // 3. TÌM KIẾM AJAX
        [HttpGet]
        public async Task<JsonResult> GetSearchSuggestions(string term)
        {
            if (string.IsNullOrEmpty(term)) return Json(null);

            var suggestions = await _context.Books
                .Where(b => b.Title!.Contains(term))
                .Select(b => new {
                    id = b.Id,
                    title = b.Title,
                    image = b.ImageUrl,
                    price = b.Price
                })
                .Take(5)
                .ToListAsync();

            return Json(suggestions);
        }

        // ==========================================
        // PHẦN DÀNH CHO ADMIN
        // ==========================================

        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            // Thêm dòng này để Admin chọn được Tác giả
            ViewData["AuthorId"] = new SelectList(_context.Authors, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
            ViewData["AuthorId"] = new SelectList(_context.Authors, "Id", "Name", book.AuthorId);
            return View(book);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
            ViewData["AuthorId"] = new SelectList(_context.Authors, "Id", "Name", book.AuthorId);
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookExists(book.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
            ViewData["AuthorId"] = new SelectList(_context.Authors, "Id", "Name", book.AuthorId);
            return View(book);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (book == null) return NotFound();

            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null) _context.Books.Remove(book);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.Id == id);
        }
    }
}