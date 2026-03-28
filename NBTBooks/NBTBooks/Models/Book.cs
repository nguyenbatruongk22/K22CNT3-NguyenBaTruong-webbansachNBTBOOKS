namespace NBTBooks.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public int Price { get; set; }
        public int? OldPrice { get; set; }
        public string? ImageUrl { get; set; }

        // Ví dụ: "FlashSale" hoặc "BestSeller"
        public string? Type { get; set; }
        public string? Description { get; set; }

        // GIỮ NGUYÊN cột này để không lỗi code cũ của ông
        public string? Category { get; set; }

        // --- THÊM CÁC DÒNG DƯỚI ĐÂY ĐỂ HẾT LỖI CONTROLLER ---

        // Khóa ngoại nối sang bảng Category (Hết lỗi CategoryId)
        public int? CategoryId { get; set; }
        public virtual Category? CategoryData { get; set; }

        // Khóa ngoại nối sang bảng Author (Để đủ 11 bảng chuẩn hóa)
        public int? AuthorId { get; set; }
        public virtual Author? Author { get; set; }
        // Một cuốn sách có thể có nhiều lượt đánh giá
        public virtual ICollection<Review>? Reviews { get; set; }

        // ----------------------------------------------------
        public double AverageRating
        {
            get
            {
                if (Reviews == null || !Reviews.Any()) return 0;
                return Math.Round(Reviews.Average(r => r.Rating), 1);
            }
        }

        public int DiscountPercent
        {
            get
            {
                if (OldPrice.HasValue && OldPrice.Value > Price && OldPrice.Value > 0)
                {
                    double ratio = (double)(OldPrice.Value - Price) / OldPrice.Value;
                    return (int)(ratio * 100);
                }
                return 0;
            }
        }
    }
}