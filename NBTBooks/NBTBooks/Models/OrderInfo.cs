namespace NBTBooks.Models
{
    // Nếu ông dùng OrderInfo làm bảng chính trong SQL, hãy sửa thành:
    public class OrderInfo
    {
        public int Id { get; set; } // Bắt buộc phải có Id để làm khóa chính
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public decimal? TotalAmount { get; set; } // Cột này đang gây lỗi ở Dashboard nếu bị Null
        public DateTime? OrderDate { get; set; }  // Cột này cũng vậy
        public string? Status { get; set; }
        public string? PaymentMethod { get; set; }
    }
}