namespace NBTBooks.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int? UserId { get; set; }

        
        public int BookId { get; set; }

        public int Quantity { get; set; }

        // Đây là đối tượng Book để hiển thị thông tin lên Web
        public virtual Book Book { get; set; }
    }
}