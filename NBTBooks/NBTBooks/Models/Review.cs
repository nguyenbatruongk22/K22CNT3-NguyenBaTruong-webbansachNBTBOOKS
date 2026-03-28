using System;
using System.ComponentModel.DataAnnotations;

namespace NBTBooks.Models
{
    public class Review
    {
        public int Id { get; set; }

        // Liên kết với sách được đánh giá
        public int BookId { get; set; }
        public virtual Book? Book { get; set; }

        // Liên kết với người dùng đánh giá (Nếu ông dùng User)
        public int? UserId { get; set; }
        public virtual User? User { get; set; }

        [Range(1, 5, ErrorMessage = "Vui lòng chọn từ 1 đến 5 sao")]
        public int Rating { get; set; } // Số sao

        public string? Comment { get; set; } // Nội dung bình luận

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}