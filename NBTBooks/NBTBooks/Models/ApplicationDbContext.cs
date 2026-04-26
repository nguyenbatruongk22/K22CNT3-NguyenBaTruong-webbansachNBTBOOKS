using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace NBTBooks.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // --- KHAI BÁO CÁC BẢNG TRONG DATABASE (Phải nằm ở đây) ---
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }

        // Hai dòng này phải để ở đây thì Controller mới hết lỗi đỏ
        public DbSet<Author> Authors { get; set; }
        public DbSet<Review> Reviews { get; set; }

        // Nếu ông làm đủ 11 bảng thì thêm nốt các bảng này:
        public DbSet<Banner> Banners { get; set; }
        // public DbSet<Role> Roles { get; set; } // Nếu có model Role
        public DbSet<CartItem> CartItems { get; set; }
    }

    // --- MODEL: USER ---
    public class User
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
    }

    // --- MODEL: ORDER ---
    public class Order
    {
        public int Id { get; set; }
        public string? UserName { get; set; }
        public DateTime? OrderDate { get; set; } = DateTime.Now;
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public int? TotalAmount { get; set; }
        public string? Status { get; set; } = "Chờ xác nhận";
        public List<OrderItem>? OrderItems { get; set; } = new List<OrderItem>();
    }

    // --- MODEL: ORDER ITEM ---
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int? BookId { get; set; }
        public string? Title { get; set; }
        public int? Price { get; set; }
        public int? Quantity { get; set; }
        

        // ĐÃ XÓA 2 DÒNG DBSET SAI LẦM Ở ĐÂY
    }
} 