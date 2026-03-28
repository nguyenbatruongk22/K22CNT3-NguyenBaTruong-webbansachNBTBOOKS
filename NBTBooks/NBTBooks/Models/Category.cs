namespace NBTBooks.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }

        // Liên kết với danh sách sách thuộc danh mục này
        public ICollection<Book>? Books { get; set; }
    }
}