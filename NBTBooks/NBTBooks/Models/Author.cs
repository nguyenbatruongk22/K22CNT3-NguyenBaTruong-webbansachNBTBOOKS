using System.Collections.Generic;

namespace NBTBooks.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        // Thêm trường này để chứa ảnh tác giả
        public string? ImageUrl { get; set; }

        public string? Biography { get; set; }

        public virtual ICollection<Book>? Books { get; set; }
    }
}