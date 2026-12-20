using Microsoft.EntityFrameworkCore;

namespace CongChua.Models
{
    public class CongChuaHotelContext : DbContext
    {
        public CongChuaHotelContext(DbContextOptions<CongChuaHotelContext> options) : base(options)
        {
        }

        public DbSet<Building> Buildings => Set<Building>();
        public DbSet<Floor> Floors => Set<Floor>();
        public DbSet<RoomType> RoomTypes => Set<RoomType>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Guest> Guests => Set<Guest>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<BookingRoom> BookingRooms => Set<BookingRoom>();
        public DbSet<BookingRoomNight> BookingRoomNights => Set<BookingRoomNight>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Inventory> Inventories => Set<Inventory>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<MaintenanceRequest> MaintenanceRequests => Set<MaintenanceRequest>();
        public DbSet<HousekeepingTask> HousekeepingTasks => Set<HousekeepingTask>();
        public DbSet<RestaurantOrder> RestaurantOrders => Set<RestaurantOrder>();
        public DbSet<HotelSetting> HotelSettings => Set<HotelSetting>();
        public DbSet<NewsPost> NewsPosts => Set<NewsPost>();
        public DbSet<Offer> Offers => Set<Offer>();
        public DbSet<ChatSession> ChatSessions => Set<ChatSession>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================================================================
            // ÁNH XẠ TOÀN BỘ BẢNG & CỘT SANG CƠ SỞ DỮ LIỆU TIẾNG VIỆT (CongChua_SQLServer_VN.sql)
            // =========================================================================

            modelBuilder.Entity<Building>(e =>
            {
                e.ToTable("ToaNha");
                e.HasKey(x => x.BuildingId);
                e.Property(x => x.BuildingId).HasColumnName("MaToaNha");
                e.Property(x => x.Code).HasColumnName("MaCode");
                e.Property(x => x.Name).HasColumnName("TenToaNha");
                e.Property(x => x.TotalFloors).HasColumnName("TongSoTang");
                e.Property(x => x.ManagerName).HasColumnName("TenQuanLy");
                e.Property(x => x.Status).HasColumnName("TrangThai");
                e.Property(x => x.Description).HasColumnName("MoTa");
            });

            modelBuilder.Entity<ContactMessage>(e =>
            {
                e.ToTable("TinNhanLienHe");
                e.HasKey(x => x.ContactMessageId);
                e.Property(x => x.ContactMessageId).HasColumnName("MaTinNhan");
                e.Property(x => x.FullName).HasColumnName("HoTen");
                e.Property(x => x.Email).HasColumnName("Email");
                e.Property(x => x.Phone).HasColumnName("SoDienThoai");
                e.Property(x => x.Subject).HasColumnName("TieuDe");
                e.Property(x => x.Message).HasColumnName("NoiDung");
                e.Property(x => x.IsRead).HasColumnName("DaDoc");
                e.Property(x => x.CreatedAt).HasColumnName("NgayTao");
            });

            modelBuilder.Entity<Department>(e =>
            {
                e.ToTable("PhongBan");
                e.HasKey(x => x.DepartmentId);
                e.Property(x => x.DepartmentId).HasColumnName("MaPhongBan");
                e.Property(x => x.Code).HasColumnName("MaCode");
                e.Property(x => x.Name).HasColumnName("TenPhongBan");
                e.Property(x => x.HeadName).HasColumnName("TruongPhong");
                e.Property(x => x.MonthlyBudget).HasColumnName("NganSachThang");
                e.Property(x => x.Description).HasColumnName("MoTa");
            });

            modelBuilder.Entity<HotelSetting>(e =>
            {
                e.ToTable("CaiDatKhachSan");
                e.HasKey(x => x.HotelSettingId);
                e.Property(x => x.HotelSettingId).HasColumnName("MaCaiDat");
                e.Property(x => x.Key).HasColumnName("Khoa");
                e.Property(x => x.Label).HasColumnName("Nhan");
                e.Property(x => x.Value).HasColumnName("GiaTri");
                e.HasIndex(x => x.Key).IsUnique();
            });

            modelBuilder.Entity<NewsPost>(e =>
            {
                e.ToTable("TinTuc");
                e.HasKey(x => x.NewsPostId);
                e.Property(x => x.NewsPostId).HasColumnName("MaTinTuc");
                e.Property(x => x.Title).HasColumnName("TieuDe");
                e.Property(x => x.Category).HasColumnName("DanhMuc");
                e.Property(x => x.Summary).HasColumnName("TomTat");
                e.Property(x => x.Content).HasColumnName("NoiDung");
                e.Property(x => x.ImageUrl).HasColumnName("DuongDanAnh");
                e.Property(x => x.Author).HasColumnName("TacGia");
                e.Property(x => x.PublishedAt).HasColumnName("NgayDang");
            });

            modelBuilder.Entity<Offer>(e =>
            {
                e.ToTable("UuDai");
                e.HasKey(x => x.OfferId);
                e.Property(x => x.OfferId).HasColumnName("MaUuDai");
                e.Property(x => x.Title).HasColumnName("TieuDe");
                e.Property(x => x.PromoCode).HasColumnName("MaKhuyenMai");
                e.Property(x => x.Badge).HasColumnName("Nhan");
                e.Property(x => x.PriceFrom).HasColumnName("GiaTu");
                e.Property(x => x.Summary).HasColumnName("TomTat");
                e.Property(x => x.Details).HasColumnName("ChiTiet");
                e.Property(x => x.ImageUrl).HasColumnName("DuongDanAnh");
                e.Property(x => x.ValidUntil).HasColumnName("HanSuDung");
                e.Property(x => x.IsActive).HasColumnName("HoatDong");
            });

            modelBuilder.Entity<Permission>(e =>
            {
                e.ToTable("Quyen");
                e.HasKey(x => x.PermissionId);
                e.Property(x => x.PermissionId).HasColumnName("MaQuyen");
                e.Property(x => x.Code).HasColumnName("MaCode");
                e.Property(x => x.Name).HasColumnName("TenQuyen");
                e.Property(x => x.Module).HasColumnName("PhanHe");
            });

            modelBuilder.Entity<RestaurantOrder>(e =>
            {
                e.ToTable("DonNhaHang");
                e.HasKey(x => x.RestaurantOrderId);
                e.Property(x => x.RestaurantOrderId).HasColumnName("MaDonNhaHang");
                e.Property(x => x.VenueName).HasColumnName("TenDiaDiem");
                e.Property(x => x.GuestName).HasColumnName("TenKhach");
                e.Property(x => x.Phone).HasColumnName("SoDienThoai");
                e.Property(x => x.TableOrRoom).HasColumnName("BanHoacPhong");
                e.Property(x => x.ReservationTime).HasColumnName("ThoiGianDat");
                e.Property(x => x.GuestsCount).HasColumnName("SoKhach");
                e.Property(x => x.OrderItems).HasColumnName("DanhSachMon");
                e.Property(x => x.TotalAmount).HasColumnName("TongTien");
                e.Property(x => x.Status).HasColumnName("TrangThai");
                e.Property(x => x.CreatedAt).HasColumnName("NgayTao");
            });

            modelBuilder.Entity<Review>(e =>
            {
                e.ToTable("DanhGia");
                e.HasKey(x => x.ReviewId);
                e.Property(x => x.ReviewId).HasColumnName("MaDanhGia");
                e.Property(x => x.GuestName).HasColumnName("TenKhach");
                e.Property(x => x.Location).HasColumnName("DiaDiem");
                e.Property(x => x.Rating).HasColumnName("DiemDanhGia");
                e.Property(x => x.RoomStayed).HasColumnName("PhongDaO");
                e.Property(x => x.Comment).HasColumnName("BinhLuan");
                e.Property(x => x.IsApproved).HasColumnName("DaDuyet");
                e.Property(x => x.CreatedAt).HasColumnName("NgayTao");
            });

            modelBuilder.Entity<Role>(e =>
            {
                e.ToTable("VaiTro");
                e.HasKey(x => x.RoleId);
                e.Property(x => x.RoleId).HasColumnName("MaVaiTro");
                e.Property(x => x.Name).HasColumnName("TenVaiTro");
                e.Property(x => x.Description).HasColumnName("MoTa");
            });

            modelBuilder.Entity<RoomType>(e =>
            {
                e.ToTable("LoaiPhong");
                e.HasKey(x => x.RoomTypeId);
                e.Property(x => x.RoomTypeId).HasColumnName("MaLoaiPhong");
                e.Property(x => x.Code).HasColumnName("MaCode");
                e.Property(x => x.Name).HasColumnName("TenLoaiPhong");
                e.Property(x => x.Category).HasColumnName("PhanHang");
                e.Property(x => x.BasePrice).HasColumnName("GiaCoBan");
                e.Property(x => x.WeekendPrice).HasColumnName("GiaCuoiTuan");
                e.Property(x => x.AreaSqm).HasColumnName("DienTich");
                e.Property(x => x.MaxAdults).HasColumnName("SoNguoiLon");
                e.Property(x => x.MaxChildren).HasColumnName("SoTreEm");
                e.Property(x => x.BedType).HasColumnName("LoaiGiuong");
                e.Property(x => x.ViewType).HasColumnName("HuongNhin");
                e.Property(x => x.ShortDescription).HasColumnName("MoTaNgan");
                e.Property(x => x.Description).HasColumnName("MoTa");
                e.Property(x => x.Amenities).HasColumnName("TienNghi");
                e.Property(x => x.ImageUrl).HasColumnName("DuongDanAnh");
                e.Property(x => x.IsFeatured).HasColumnName("NoiBat");
                e.Property(x => x.IsActive).HasColumnName("HoatDong");
            });

            modelBuilder.Entity<Service>(e =>
            {
                e.ToTable("DichVu");
                e.HasKey(x => x.ServiceId);
                e.Property(x => x.ServiceId).HasColumnName("MaDichVu");
                e.Property(x => x.Code).HasColumnName("MaCode");
                e.Property(x => x.Name).HasColumnName("TenDichVu");
                e.Property(x => x.Category).HasColumnName("DanhMuc");
                e.Property(x => x.Price).HasColumnName("DonGia");
                e.Property(x => x.Unit).HasColumnName("DonVi");
                e.Property(x => x.OpeningHours).HasColumnName("GioMoCua");
                e.Property(x => x.Location).HasColumnName("ViTri");
                e.Property(x => x.Description).HasColumnName("MoTa");
                e.Property(x => x.ImageUrl).HasColumnName("DuongDanAnh");
                e.Property(x => x.IsActive).HasColumnName("HoatDong");
            });

            modelBuilder.Entity<Supplier>(e =>
            {
                e.ToTable("NhaCungCap");
                e.HasKey(x => x.SupplierId);
                e.Property(x => x.SupplierId).HasColumnName("MaNhaCungCap");
                e.Property(x => x.Code).HasColumnName("MaCode");
                e.Property(x => x.Name).HasColumnName("TenNhaCungCap");
                e.Property(x => x.Category).HasColumnName("DanhMuc");
                e.Property(x => x.ContactPerson).HasColumnName("NguoiLienHe");
                e.Property(x => x.Phone).HasColumnName("SoDienThoai");
                e.Property(x => x.Email).HasColumnName("Email");
                e.Property(x => x.Address).HasColumnName("DiaChi");
                e.Property(x => x.IsActive).HasColumnName("HoatDong");
            });

            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("NguoiDung");
                e.HasKey(x => x.UserId);
                e.Property(x => x.UserId).HasColumnName("MaNguoiDung");
                e.Property(x => x.Username).HasColumnName("TenDangNhap");
                e.Property(x => x.Email).HasColumnName("Email");
                e.Property(x => x.PasswordHash).HasColumnName("MatKhauMaHoa");
                e.Property(x => x.FullName).HasColumnName("HoTen");
                e.Property(x => x.Phone).HasColumnName("SoDienThoai");
                e.Property(x => x.IsActive).HasColumnName("HoatDong");
                e.Property(x => x.CreatedAt).HasColumnName("NgayTao");
                e.Property(x => x.LastLoginAt).HasColumnName("DangNhapCuoi");
                e.HasIndex(x => x.Email).IsUnique();
                e.HasIndex(x => x.Username).IsUnique();
            });

            modelBuilder.Entity<Floor>(e =>
            {
                e.ToTable("Tang");
                e.HasKey(x => x.FloorId);
                e.Property(x => x.FloorId).HasColumnName("MaTang");
                e.Property(x => x.BuildingId).HasColumnName("MaToaNha");
                e.Property(x => x.FloorNumber).HasColumnName("SoTang");
                e.Property(x => x.Name).HasColumnName("TenTang");
                e.HasOne(x => x.Building).WithMany(b => b.Floors).HasForeignKey(x => x.BuildingId);
            });

            modelBuilder.Entity<Employee>(e =>
            {
                e.ToTable("NhanVien");
                e.HasKey(x => x.EmployeeId);
                e.Property(x => x.EmployeeId).HasColumnName("MaNhanVien");
                e.Property(x => x.EmployeeCode).HasColumnName("MaCode");
                e.Property(x => x.FullName).HasColumnName("HoTen");
                e.Property(x => x.DepartmentId).HasColumnName("MaPhongBan");
                e.Property(x => x.Position).HasColumnName("ChucVu");
                e.Property(x => x.Email).HasColumnName("Email");
                e.Property(x => x.Phone).HasColumnName("SoDienThoai");
                e.Property(x => x.Address).HasColumnName("DiaChi");
                e.Property(x => x.Shift).HasColumnName("CaLamViec");
                e.Property(x => x.BaseSalary).HasColumnName("LuongCoBan");
                e.Property(x => x.HireDate).HasColumnName("NgayVaoLam");
                e.Property(x => x.Status).HasColumnName("TrangThai");
                e.HasOne(x => x.Department).WithMany(d => d.Employees).HasForeignKey(x => x.DepartmentId);
            });

            modelBuilder.Entity<RolePermission>(e =>
            {
                e.ToTable("VaiTroQuyen");
                e.HasKey(rp => new { rp.RoleId, rp.PermissionId });
                e.Property(x => x.RoleId).HasColumnName("MaVaiTro");
                e.Property(x => x.PermissionId).HasColumnName("MaQuyen");
                e.HasOne(rp => rp.Role).WithMany(r => r.RolePermissions).HasForeignKey(rp => rp.RoleId);
                e.HasOne(rp => rp.Permission).WithMany(p => p.RolePermissions).HasForeignKey(rp => rp.PermissionId);
            });

            modelBuilder.Entity<Inventory>(e =>
            {
                e.ToTable("KhoVatTu");
                e.HasKey(x => x.InventoryId);
                e.Property(x => x.InventoryId).HasColumnName("MaVatTu");
                e.Property(x => x.Sku).HasColumnName("MaSku");
                e.Property(x => x.Name).HasColumnName("TenVatTu");
                e.Property(x => x.Category).HasColumnName("DanhMuc");
                e.Property(x => x.Unit).HasColumnName("DonVi");
                e.Property(x => x.QuantityInStock).HasColumnName("SoLuongTon");
                e.Property(x => x.MinStockLevel).HasColumnName("TonToiThieu");
                e.Property(x => x.UnitCost).HasColumnName("DonGiaNhap");
                e.Property(x => x.SupplierId).HasColumnName("MaNhaCungCap");
                e.Property(x => x.LastUpdated).HasColumnName("CapNhatCuoi");
                e.HasOne(i => i.Supplier).WithMany(s => s.InventoryItems).HasForeignKey(i => i.SupplierId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Guest>(e =>
            {
                e.ToTable("KhachHang");
                e.HasKey(x => x.GuestId);
                e.Property(x => x.GuestId).HasColumnName("MaKhachHang");
                e.Property(x => x.UserId).HasColumnName("MaNguoiDung");
                e.Property(x => x.FullName).HasColumnName("HoTen");
                e.Property(x => x.Email).HasColumnName("Email");
                e.Property(x => x.Phone).HasColumnName("SoDienThoai");
                e.Property(x => x.IdNumber).HasColumnName("SoGiayTo");
                e.Property(x => x.Nationality).HasColumnName("QuocTich");
                e.Property(x => x.Address).HasColumnName("DiaChi");
                e.Property(x => x.LoyaltyTier).HasColumnName("HangThanhVien");
                e.Property(x => x.LoyaltyPoints).HasColumnName("DiemTichLuy");
                e.Property(x => x.Preferences).HasColumnName("SoThich");
                e.Property(x => x.CreatedAt).HasColumnName("NgayTao");
                e.HasOne(g => g.User).WithMany().HasForeignKey(g => g.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<UserRole>(e =>
            {
                e.ToTable("NguoiDungVaiTro");
                e.HasKey(ur => new { ur.UserId, ur.RoleId });
                e.Property(x => x.UserId).HasColumnName("MaNguoiDung");
                e.Property(x => x.RoleId).HasColumnName("MaVaiTro");
                e.HasOne(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserId);
                e.HasOne(ur => ur.Role).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.RoleId);
            });

            modelBuilder.Entity<Room>(e =>
            {
                e.ToTable("Phong");
                e.HasKey(x => x.RoomId);
                e.Property(x => x.RoomId).HasColumnName("MaPhong");
                e.Property(x => x.RoomNumber).HasColumnName("SoPhong");
                e.Property(x => x.BuildingId).HasColumnName("MaToaNha");
                e.Property(x => x.FloorId).HasColumnName("MaTang");
                e.Property(x => x.RoomTypeId).HasColumnName("MaLoaiPhong");
                e.Property(x => x.Status).HasColumnName("TrangThai");
                e.Property(x => x.HousekeepingStaff).HasColumnName("NhanVienBuongPhong");
                e.Property(x => x.Notes).HasColumnName("GhiChu");
                e.Property(x => x.IsActive).HasColumnName("HoatDong");
                e.HasIndex(r => r.RoomNumber).IsUnique();
                e.HasOne(r => r.Building).WithMany(b => b.Rooms).HasForeignKey(r => r.BuildingId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(r => r.Floor).WithMany(f => f.Rooms).HasForeignKey(r => r.FloorId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(r => r.RoomType).WithMany(rt => rt.Rooms).HasForeignKey(r => r.RoomTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Booking>(e =>
            {
                e.ToTable("DatPhong");
                e.HasKey(x => x.BookingId);
                e.Property(x => x.BookingId).HasColumnName("MaDatPhong");
                e.Property(x => x.BookingCode).HasColumnName("MaCode");
                e.Property(x => x.GuestId).HasColumnName("MaKhachHang");
                e.Property(x => x.CheckInDate).HasColumnName("NgayNhanPhong");
                e.Property(x => x.CheckOutDate).HasColumnName("NgayTraPhong");
                e.Property(x => x.Adults).HasColumnName("SoNguoiLon");
                e.Property(x => x.Children).HasColumnName("SoTreEm");
                e.Property(x => x.SubTotal).HasColumnName("TamTinh");
                e.Property(x => x.TaxAmount).HasColumnName("TienThue");
                e.Property(x => x.DiscountAmount).HasColumnName("GiamGia");
                e.Property(x => x.TotalAmount).HasColumnName("TongTien");
                e.Property(x => x.DepositAmount).HasColumnName("TienCoc");
                e.Property(x => x.Status).HasColumnName("TrangThai");
                e.Property(x => x.Source).HasColumnName("NguonDat");
                e.Property(x => x.PaymentMethod).HasColumnName("PhuongThucThanhToan");
                e.Property(x => x.SpecialRequests).HasColumnName("YeuCauDacBiet");
                e.Property(x => x.CreatedAt).HasColumnName("NgayTao");
                e.Property(x => x.UpdatedAt).HasColumnName("NgayCapNhat");
                e.HasIndex(b => b.BookingCode).IsUnique();
                e.HasOne(b => b.Guest).WithMany(g => g.Bookings).HasForeignKey(b => b.GuestId);
            });

            modelBuilder.Entity<HousekeepingTask>(e =>
            {
                e.ToTable("CongViecBuongPhong");
                e.HasKey(x => x.HousekeepingTaskId);
                e.Property(x => x.HousekeepingTaskId).HasColumnName("MaCongViec");
                e.Property(x => x.RoomId).HasColumnName("MaPhong");
                e.Property(x => x.AssignedStaff).HasColumnName("NhanVienPhuTrach");
                e.Property(x => x.TaskType).HasColumnName("LoaiCongViec");
                e.Property(x => x.Priority).HasColumnName("DoUuTien");
                e.Property(x => x.Status).HasColumnName("TrangThai");
                e.Property(x => x.Notes).HasColumnName("GhiChu");
                e.Property(x => x.ScheduledDate).HasColumnName("NgayLenLich");
                e.Property(x => x.CompletedAt).HasColumnName("NgayHoanThanh");
                e.HasOne(h => h.Room).WithMany().HasForeignKey(h => h.RoomId);
            });

            modelBuilder.Entity<MaintenanceRequest>(e =>
            {
                e.ToTable("YeuCauBaoTri");
                e.HasKey(x => x.MaintenanceRequestId);
                e.Property(x => x.MaintenanceRequestId).HasColumnName("MaBaoTri");
                e.Property(x => x.RoomId).HasColumnName("MaPhong");
                e.Property(x => x.Title).HasColumnName("TieuDe");
                e.Property(x => x.Description).HasColumnName("MoTa");
                e.Property(x => x.Priority).HasColumnName("DoUuTien");
                e.Property(x => x.Status).HasColumnName("TrangThai");
                e.Property(x => x.AssignedTo).HasColumnName("NguoiXuLy");
                e.Property(x => x.CreatedAt).HasColumnName("NgayTao");
                e.Property(x => x.CompletedAt).HasColumnName("NgayHoanThanh");
                e.HasOne(m => m.Room).WithMany().HasForeignKey(m => m.RoomId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<BookingRoomNight>(e =>
            {
                e.ToTable("DemDatPhong");
                e.HasKey(x => x.BookingRoomNightId);
                e.Property(x => x.BookingRoomNightId).HasColumnName("MaDemDatPhong");
                e.Property(x => x.BookingId).HasColumnName("MaDatPhong");
                e.Property(x => x.RoomTypeId).HasColumnName("MaLoaiPhong");
                e.Property(x => x.RoomId).HasColumnName("MaPhong");
                e.Property(x => x.StayDate).HasColumnName("NgayLuuTru");
                e.Property(x => x.NightRate).HasColumnName("GiaDem");
                e.HasOne(bn => bn.Booking).WithMany(b => b.BookingRoomNights).HasForeignKey(bn => bn.BookingId);
                e.HasOne(bn => bn.RoomType).WithMany().HasForeignKey(bn => bn.RoomTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(bn => bn.Room).WithMany().HasForeignKey(bn => bn.RoomId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<BookingRoom>(e =>
            {
                e.ToTable("ChiTietDatPhong");
                e.HasKey(x => x.BookingRoomId);
                e.Property(x => x.BookingRoomId).HasColumnName("MaChiTiet");
                e.Property(x => x.BookingId).HasColumnName("MaDatPhong");
                e.Property(x => x.RoomTypeId).HasColumnName("MaLoaiPhong");
                e.Property(x => x.RoomId).HasColumnName("MaPhong");
                e.Property(x => x.Quantity).HasColumnName("SoLuong");
                e.Property(x => x.Nights).HasColumnName("SoDem");
                e.Property(x => x.UnitPrice).HasColumnName("DonGia");
                e.Property(x => x.LineTotal).HasColumnName("ThanhTien");
                e.HasOne(br => br.Booking).WithMany(b => b.BookingRooms).HasForeignKey(br => br.BookingId);
                e.HasOne(br => br.RoomType).WithMany(rt => rt.BookingRooms).HasForeignKey(br => br.RoomTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(br => br.Room).WithMany(r => r.BookingRooms).HasForeignKey(br => br.RoomId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Invoice>(e =>
            {
                e.ToTable("HoaDon");
                e.HasKey(x => x.InvoiceId);
                e.Property(x => x.InvoiceId).HasColumnName("MaHoaDon");
                e.Property(x => x.InvoiceCode).HasColumnName("MaCode");
                e.Property(x => x.BookingId).HasColumnName("MaDatPhong");
                e.Property(x => x.RoomCharges).HasColumnName("TienPhong");
                e.Property(x => x.ServiceCharges).HasColumnName("TienDichVu");
                e.Property(x => x.TaxAmount).HasColumnName("TienThue");
                e.Property(x => x.DiscountAmount).HasColumnName("GiamGia");
                e.Property(x => x.TotalAmount).HasColumnName("TongTien");
                e.Property(x => x.PaidAmount).HasColumnName("DaThanhToan");
                e.Property(x => x.Status).HasColumnName("TrangThai");
                e.Property(x => x.IssuedAt).HasColumnName("NgayXuat");
                e.Property(x => x.Notes).HasColumnName("GhiChu");
                e.HasOne(i => i.Booking).WithMany(b => b.Invoices).HasForeignKey(i => i.BookingId);
            });

            modelBuilder.Entity<Payment>(e =>
            {
                e.ToTable("ThanhToan");
                e.HasKey(x => x.PaymentId);
                e.Property(x => x.PaymentId).HasColumnName("MaThanhToan");
                e.Property(x => x.InvoiceId).HasColumnName("MaHoaDon");
                e.Property(x => x.Amount).HasColumnName("SoTien");
                e.Property(x => x.PaymentMethod).HasColumnName("PhuongThuc");
                e.Property(x => x.TransactionRef).HasColumnName("MaGiaoDich");
                e.Property(x => x.Status).HasColumnName("TrangThai");
                e.Property(x => x.PaidAt).HasColumnName("NgayThanhToan");
                e.Property(x => x.Notes).HasColumnName("GhiChu");
                e.Property(x => x.GatewayName).HasColumnName("CongThanhToan");
                e.Property(x => x.ExternalOrderId).HasColumnName("MaDonNgoai");
                e.Property(x => x.ExternalTransId).HasColumnName("MaGiaoDichNgoai");
                e.Property(x => x.RefundTransId).HasColumnName("MaGiaoDichHoan");
                e.Property(x => x.RefundedAmount).HasColumnName("SoTienDaHoan");
                e.Property(x => x.UpdatedAt).HasColumnName("NgayCapNhat");
                e.HasOne(p => p.Invoice).WithMany(i => i.Payments).HasForeignKey(p => p.InvoiceId);
                e.HasIndex(p => p.ExternalOrderId).IsUnique().HasFilter("[MaDonNgoai] IS NOT NULL");
            });

            modelBuilder.Entity<PaymentTransaction>(e =>
            {
                e.ToTable("GiaoDichThanhToan");
                e.HasKey(x => x.PaymentTransactionId);
                e.Property(x => x.PaymentTransactionId).HasColumnName("MaGiaoDichTT");
                e.Property(x => x.OrderId).HasColumnName("MaDonGiaoDich");
                e.Property(x => x.RequestId).HasColumnName("MaYeuCau");
                e.Property(x => x.GatewayName).HasColumnName("CongThanhToan");
                e.Property(x => x.TargetType).HasColumnName("LoaiDoiTuong");
                e.Property(x => x.BookingId).HasColumnName("MaDatPhong");
                e.Property(x => x.InvoiceId).HasColumnName("MaHoaDon");
                e.Property(x => x.RestaurantOrderId).HasColumnName("MaDonNhaHang");
                e.Property(x => x.PaymentId).HasColumnName("MaThanhToan");
                e.Property(x => x.OrderCode).HasColumnName("MaDonHang");
                e.Property(x => x.PayOption).HasColumnName("HinhThucThanhToan");
                e.Property(x => x.Amount).HasColumnName("SoTien");
                e.Property(x => x.Status).HasColumnName("TrangThai");
                e.Property(x => x.PayUrl).HasColumnName("DuongDanThanhToan");
                e.Property(x => x.GatewayTransId).HasColumnName("MaGiaoDichCong");
                e.Property(x => x.ResultCode).HasColumnName("MaKetQua");
                e.Property(x => x.ResultMessage).HasColumnName("ThongDiepKetQua");
                e.Property(x => x.IpnProcessedCount).HasColumnName("SoLanNhanIPN");
                e.Property(x => x.RefundTransId).HasColumnName("MaGiaoDichHoan");
                e.Property(x => x.RefundAmount).HasColumnName("SoTienHoan");
                e.Property(x => x.RefundReason).HasColumnName("LyDoHoan");
                e.Property(x => x.ExpiresAt).HasColumnName("ThoiGianHetHan");
                e.Property(x => x.CreatedAt).HasColumnName("NgayTao");
                e.Property(x => x.UpdatedAt).HasColumnName("NgayCapNhat");
                e.Property(x => x.CompletedAt).HasColumnName("NgayHoanThanh");
                e.Property(x => x.RefundedAt).HasColumnName("NgayHoanTien");

                e.HasIndex(pt => pt.OrderId).IsUnique();
                e.HasOne(pt => pt.Booking).WithMany().HasForeignKey(pt => pt.BookingId)
                    .OnDelete(DeleteBehavior.NoAction);
                e.HasOne(pt => pt.Invoice).WithMany().HasForeignKey(pt => pt.InvoiceId)
                    .OnDelete(DeleteBehavior.NoAction);
                e.HasOne(pt => pt.RestaurantOrder).WithMany().HasForeignKey(pt => pt.RestaurantOrderId)
                    .OnDelete(DeleteBehavior.NoAction);
                e.HasOne(pt => pt.Payment).WithMany().HasForeignKey(pt => pt.PaymentId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<ChatSession>(e =>
            {
                e.ToTable("PhienTroChuyen");
                e.HasKey(x => x.SessionId);
                e.Property(x => x.SessionId).HasColumnName("MaPhien");
                e.Property(x => x.SessionToken).HasColumnName("MaPhienCode");
                e.Property(x => x.UserId).HasColumnName("MaNguoiDung");
                e.Property(x => x.CustomerName).HasColumnName("TenKhach");
                e.Property(x => x.CustomerEmail).HasColumnName("EmailKhach");
                e.Property(x => x.CustomerPhone).HasColumnName("SoDienThoai");
                e.Property(x => x.Status).HasColumnName("TrangThai");
                e.Property(x => x.EscalationReason).HasColumnName("LyDoChuyenQuanLy");
                e.Property(x => x.AssignedManagerId).HasColumnName("MaQuanLyPhuTrach");
                e.Property(x => x.LastMessagePreview).HasColumnName("TinNhanCuoi");
                e.Property(x => x.UnreadForManager).HasColumnName("ChuaDocQuanLy");
                e.Property(x => x.CreatedAt).HasColumnName("NgayTao");
                e.Property(x => x.UpdatedAt).HasColumnName("NgayCapNhat");
                e.Property(x => x.EscalatedAt).HasColumnName("NgayChuyenQuanLy");
                e.Property(x => x.ClosedAt).HasColumnName("NgayDong");

                e.HasIndex(x => x.SessionToken).IsUnique();
                e.HasIndex(x => x.Status);
                e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.NoAction);
                e.HasOne(x => x.AssignedManager).WithMany().HasForeignKey(x => x.AssignedManagerId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<ChatMessage>(e =>
            {
                e.ToTable("TinNhanTroChuyen");
                e.HasKey(x => x.MessageId);
                e.Property(x => x.MessageId).HasColumnName("MaTinNhan");
                e.Property(x => x.SessionId).HasColumnName("MaPhien");
                e.Property(x => x.SenderRole).HasColumnName("VaiTroNguoiGui");
                e.Property(x => x.SenderName).HasColumnName("TenNguoiGui");
                e.Property(x => x.Content).HasColumnName("NoiDung");
                e.Property(x => x.IsEscalationTrigger).HasColumnName("LaYeuCauGapQuanLy");
                e.Property(x => x.CreatedAt).HasColumnName("NgayGui");

                e.HasIndex(x => x.SessionId);
                e.HasOne(x => x.Session).WithMany(s => s.Messages).HasForeignKey(x => x.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Cấu hình chuẩn decimal(18, 2) cho SQL Server trên toàn bộ cột tiền tệ
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var prop in entityType.GetProperties())
                {
                    if (prop.ClrType == typeof(decimal) || prop.ClrType == typeof(decimal?))
                    {
                        prop.SetPrecision(18);
                        prop.SetScale(2);
                    }
                }
            }
        }
    }
}
