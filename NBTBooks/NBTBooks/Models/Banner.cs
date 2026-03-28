namespace NBTBooks.Models
{
    public class Banner
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = ""; // Đường dẫn ảnh banner
        public string? LinkUrl { get; set; }       // Link khi nhấn vào banner (nếu có)
        public bool IsActive { get; set; } = true; // Hiện hoặc ẩn banner
    }
}