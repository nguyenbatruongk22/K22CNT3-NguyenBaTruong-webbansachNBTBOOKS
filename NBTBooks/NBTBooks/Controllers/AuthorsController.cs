using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NBTBooks.Models; 


namespace NBTBooks.Controllers
{
    public class AuthorsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Link sẽ có dạng: /Authors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var author = await _context.Authors
                .Include(a => a.Books) // Quan trọng: Để hiện danh sách sách của tác giả
                .FirstOrDefaultAsync(m => m.Id == id);

            if (author == null) return NotFound();

            return View(author);
        }
    }
}