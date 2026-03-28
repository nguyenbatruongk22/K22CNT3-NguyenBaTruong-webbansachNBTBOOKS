USE NBTBooksDB;
GO

-------------------------------------------------------
-- PHẦN A: KHỞI TẠO 11 BẢNG (Dành cho báo cáo mục 2.3.1)
-------------------------------------------------------

-- 1. Bảng Quyền (Roles)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'Roles')
CREATE TABLE Roles (Id INT PRIMARY KEY IDENTITY(1,1), Name NVARCHAR(50) NOT NULL);

-- 2. Bảng Người dùng (Users)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'Users')
CREATE TABLE Users (Id INT PRIMARY KEY IDENTITY(1,1), UserName NVARCHAR(100) NOT NULL, Email NVARCHAR(100) UNIQUE, Password NVARCHAR(MAX) NOT NULL, FullName NVARCHAR(200), CreatedAt DATETIME DEFAULT GETDATE());

-- 3. Bảng Trung gian Phân quyền (UserRoles)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'UserRoles')
CREATE TABLE UserRoles (UserId INT FOREIGN KEY REFERENCES Users(Id), RoleId INT FOREIGN KEY REFERENCES Roles(Id), PRIMARY KEY (UserId, RoleId));

-- 4. Bảng Danh mục (Categories)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'Categories')
CREATE TABLE Categories (Id INT PRIMARY KEY IDENTITY(1,1), Name NVARCHAR(100) NOT NULL, Description NVARCHAR(MAX));

-- 5. Bảng Tác giả (Authors)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'Authors')
CREATE TABLE Authors (Id INT PRIMARY KEY IDENTITY(1,1), Name NVARCHAR(200) NOT NULL, Biography NVARCHAR(MAX));

-- 6. Bảng Sách (Books) - Khớp Model Book.cs
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'Books')
CREATE TABLE Books (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    Title NVARCHAR(MAX), 
    Price INT NOT NULL, 
    OldPrice INT NULL, 
    ImageUrl NVARCHAR(MAX), 
    [Type] NVARCHAR(50), 
    Description NVARCHAR(MAX), 
    Category NVARCHAR(100), -- Cột string cũ để giữ code
    CategoryId INT NULL FOREIGN KEY REFERENCES Categories(Id),
    AuthorId INT NULL FOREIGN KEY REFERENCES Authors(Id)
);

-- 7. Bảng Đơn hàng (OrderInfo) - Khớp Model OrderInfo.cs
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'OrderInfo')
CREATE TABLE OrderInfo (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    FullName NVARCHAR(200), 
    Phone NVARCHAR(20), 
    Address NVARCHAR(MAX), 
    Email NVARCHAR(100), 
    TotalAmount DECIMAL(18,2) NULL, 
    OrderDate DATETIME NULL, 
    Status NVARCHAR(50), 
    PaymentMethod NVARCHAR(50),
    UserId INT NULL FOREIGN KEY REFERENCES Users(Id)
);

-- 8. Bảng Chi tiết đơn hàng (OrderItems)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'OrderItems')
CREATE TABLE OrderItems (Id INT PRIMARY KEY IDENTITY(1,1), OrderId INT FOREIGN KEY REFERENCES OrderInfo(Id), BookId INT FOREIGN KEY REFERENCES Books(Id), Quantity INT NOT NULL, Price INT NOT NULL);

-- 9. Bảng Giỏ hàng (CartItems)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'CartItems')
CREATE TABLE CartItems (Id INT PRIMARY KEY IDENTITY(1,1), UserId INT NULL, BookId INT FOREIGN KEY REFERENCES Books(Id), Quantity INT NOT NULL);

-- 10. Bảng Banner (Banners)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'Banners')
CREATE TABLE Banners (Id INT PRIMARY KEY IDENTITY(1,1), ImageUrl NVARCHAR(MAX) NOT NULL, LinkUrl NVARCHAR(MAX), IsActive BIT DEFAULT 1);

-- 11. Bảng Đánh giá (Reviews)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE name = 'Reviews')
CREATE TABLE Reviews (Id INT PRIMARY KEY IDENTITY(1,1), BookId INT FOREIGN KEY REFERENCES Books(Id), UserId INT NULL, Rating INT CHECK (Rating >= 1 AND Rating <= 5), Comment NVARCHAR(MAX), CreatedAt DATETIME DEFAULT GETDATE());

-------------------------------------------------------
-- PHẦN B: CƠ CHẾ THANH LỌC DỮ LIỆU (Sửa lỗi lặp Menu)
-------------------------------------------------------

-- 1. Tạm gỡ nối để không bị lỗi khóa ngoại khi xóa Categories
UPDATE Books SET CategoryId = NULL;

-- 2. Xóa sạch danh mục cũ và Reset ID về 0
DELETE FROM Categories;
DBCC CHECKIDENT ('Categories', RESEED, 0);

-- 3. Nạp lại 5 danh mục chuẩn duy nhất
INSERT INTO Categories (Name) VALUES 
(N'Kinh tế'), 
(N'Văn học'), 
(N'Kỹ năng sống'), 
(N'Ngoại ngữ'), 
(N'Trinh thám');
GO

-- 4. Tái liên kết Sách vào Danh mục mới dựa trên dữ liệu cũ
UPDATE Books SET CategoryId = (SELECT Id FROM Categories WHERE Name = N'Trinh thám') WHERE [Type] = 'FlashSale' OR Category = N'Trinh thám';
UPDATE Books SET CategoryId = (SELECT Id FROM Categories WHERE Name = N'Văn học') WHERE [Type] = 'BestSeller' OR Category = N'Văn học';
GO

USE NBTBooksDB;
GO

-- 1. Thêm dữ liệu Tác giả mẫu
INSERT INTO Authors (Name, Biography) VALUES 
(N'Higashino Keigo', N'Tác giả trinh thám nổi tiếng Nhật Bản'),
(N'Stephen King', N'Ông hoàng kinh dị Mỹ'),
(N'Jonathan Haidt', N'Nhà tâm lý học xã hội'),
(N'Paulo Coelho', N'Tác giả cuốn Nhà Giả Kim');

-- 2. Cập nhật Tác giả cho sách (Ví dụ)
UPDATE Books SET AuthorId = (SELECT Id FROM Authors WHERE Name = N'Higashino Keigo') WHERE Title LIKE N'%Bạch Dạ Hành%';
UPDATE Books SET AuthorId = (SELECT Id FROM Authors WHERE Name = N'Stephen King') WHERE Title LIKE N'%Thị Trấn Ma Cà Rồng%';
UPDATE Books SET AuthorId = (SELECT Id FROM Authors WHERE Name = N'Jonathan Haidt') WHERE Title LIKE N'%Thế hệ lo âu%';
UPDATE Books SET AuthorId = (SELECT Id FROM Authors WHERE Name = N'Paulo Coelho') WHERE Title LIKE N'%Nhà Giả Kim%';

-- 3. Cập nhật Mô tả (Tóm tắt) cho sách để khi hiện lên không bị trống
UPDATE Books SET Description = N'Một câu chuyện tình đầy ám ảnh và bi kịch giữa hai con người bị gắn kết bởi một tội ác.' WHERE Title = N'Bạch Dạ Hành';
UPDATE Books SET Description = N'Cuốn sách kinh điển về hành trình đi tìm kho báu và định mệnh của chàng chăn cừu Santiago.' WHERE Title = N'Nhà Giả Kim';

-- 4. Đảm bảo tất cả sách đều có CategoryId (Tránh bị trống trang)
UPDATE Books SET CategoryId = (SELECT Id FROM Categories WHERE Name = N'Trinh thám') WHERE CategoryId IS NULL AND [Type] = 'FlashSale';
UPDATE Books SET CategoryId = (SELECT Id FROM Categories WHERE Name = N'Văn học') WHERE CategoryId IS NULL;
GO

USE NBTBooksDB;
GO

USE NBTBooksDB;
GO

-- 1. Ép nhóm 'Kinh tế' (Nvidia, AI)
UPDATE Books 
SET CategoryId = (SELECT TOP 1 Id FROM Categories WHERE Name = N'Kinh tế')
WHERE Title LIKE N'%Nvidia%' OR Title LIKE N'%Thực chiến AI%';

-- 2. Ép nhóm 'Trinh thám' (Thị kiến và thú tội, Hội chứng E)
UPDATE Books 
SET CategoryId = (SELECT TOP 1 Id FROM Categories WHERE Name = N'Trinh thám')
WHERE Title LIKE N'%Thị kiến và thú tội%' OR Title LIKE N'%Hội chứng E%';

-- 3. Ép nhóm 'Kỹ năng sống' (Mật ngữ 12 chòm sao)
UPDATE Books 
SET CategoryId = (SELECT TOP 1 Id FROM Categories WHERE Name = N'Kỹ năng sống')
WHERE Title LIKE N'%Mật ngữ 12 chòm sao%';

-- 4. CÂU LỆNH KIỂM TRA (Nếu chạy cái này mà hiện ra danh sách là SQL đã chuẩn)
SELECT b.Title, c.Name AS TenDanhMuc, b.CategoryId
FROM Books b
INNER JOIN Categories c ON b.CategoryId = c.Id
WHERE c.Name IN (N'Kinh tế', N'Trinh thám', N'Kỹ năng sống');
GO