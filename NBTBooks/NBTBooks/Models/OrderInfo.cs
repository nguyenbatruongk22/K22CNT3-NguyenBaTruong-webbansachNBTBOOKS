namespace NBTBooks.Models
{
    
    public class OrderInfo
    {
        public int Id { get; set; } 
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public decimal? TotalAmount { get; set; } 
        public DateTime? OrderDate { get; set; }  
        public string? Status { get; set; }
        public string? PaymentMethod { get; set; }
    }
}