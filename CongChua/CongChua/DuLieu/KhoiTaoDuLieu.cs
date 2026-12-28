using CongChua.TienIch;
using Microsoft.EntityFrameworkCore;

using CongChua.Models;

namespace CongChua.DuLieu
{
    public static class KhoiTaoDuLieu
    {
        public static void KhoiTao(CongChuaContext db)
        {
            db.Database.EnsureCreated();
            DamBaoBangTroChuyenTonTai(db);

            if (db.LoaiPhong.Any())
            {
                // Bổ sung tài khoản Manager mẫu nếu CSDL đã tồn tại trước đó
                var mgrRole = db.VaiTro.FirstOrDefault(r => r.TenVaiTro == "Manager");
                if (mgrRole != null && !db.NguoiDung.Any(u => u.Email == "manager@congchuahotel.vn"))
                {
                    var uMgr = new NguoiDung
                    {
                        TenDangNhap = "manager",
                        Email = "manager@congchuahotel.vn",
                        MatKhauMaHoa = HamTienIch.MaHoaMatKhau("CC-Manager#2026!"),
                        HoTen = "Nguyễn Văn Quản Lý (Manager)",
                        SoDienThoai = "0901 000 001",
                        HoatDong = true
                    };
                    db.NguoiDung.Add(uMgr);
                    db.SaveChanges();
                    db.NguoiDungVaiTro.Add(new NguoiDungVaiTro { MaNguoiDung = uMgr.MaNguoiDung, MaVaiTro = mgrRole.MaVaiTro });
                    db.SaveChanges();
                }
                return;
            }

            // 1. Roles & Permissions
            var roleAdmin = new VaiTro { TenVaiTro = "Admin", MoTa = "Quản trị tối cao toàn hệ thống Công Chúa HMS" };
            var roleManager = new VaiTro { TenVaiTro = "Manager", MoTa = "Ban Giám đốc & Trưởng bộ phận vận hành" };
            var roleStaff = new VaiTro { TenVaiTro = "Staff", MoTa = "Nhân viên Lễ tân, Buồng phòng, Nhà hàng, Kỹ thuật" };
            var roleCustomer = new VaiTro { TenVaiTro = "Customer", MoTa = "Khách hàng hội viên website Công Chúa" };
            db.VaiTro.AddRange(roleAdmin, roleManager, roleStaff, roleCustomer);

            var perms = new[]
            {
                new Quyen { MaCode = "ROOMS_MANAGE", TenQuyen = "Quản lý phòng & hạng phòng", PhanHe = "Lưu trú" },
                new Quyen { MaCode = "BOOKINGS_MANAGE", TenQuyen = "Xác nhận, Check-in, Check-out đơn đặt", PhanHe = "Lưu trú" },
                new Quyen { MaCode = "FINANCE_MANAGE", TenQuyen = "Hóa đơn, thanh toán & doanh thu", PhanHe = "Tài chính" },
                new Quyen { MaCode = "HR_MANAGE", TenQuyen = "Quản trị nhân sự & bộ phận", PhanHe = "Nhân sự" },
                new Quyen { MaCode = "INVENTORY_MANAGE", TenQuyen = "Kho vật tư & nhà cung cấp", PhanHe = "Kho" },
                new Quyen { MaCode = "SYSTEM_ADMIN", TenQuyen = "Quản trị tài khoản, RBAC & cài đặt", PhanHe = "Hệ thống" }
            };
            db.Quyen.AddRange(perms);
            db.SaveChanges();

            foreach (var p in perms)
            {
                db.VaiTroQuyen.Add(new VaiTroQuyen { MaVaiTro = roleAdmin.MaVaiTro, MaQuyen = p.MaQuyen });
                if (p.MaCode != "SYSTEM_ADMIN")
                    db.VaiTroQuyen.Add(new VaiTroQuyen { MaVaiTro = roleManager.MaVaiTro, MaQuyen = p.MaQuyen });
            }
            db.VaiTroQuyen.Add(new VaiTroQuyen { MaVaiTro = roleStaff.MaVaiTro, MaQuyen = perms[1].MaQuyen });

            // 2. Users (Admin, Manager, Staff, Customer)
            var uAdmin = new NguoiDung
            {
                TenDangNhap = "admin",
                Email = "admin@congchuahotel.vn",
                MatKhauMaHoa = HamTienIch.MaHoaMatKhau("CC-Admin#2026!"),
                HoTen = "Quản trị viên Công Chúa",
                SoDienThoai = "0238 388 9999",
                HoatDong = true
            };
            var uManager = new NguoiDung
            {
                TenDangNhap = "manager",
                Email = "manager@congchuahotel.vn",
                MatKhauMaHoa = HamTienIch.MaHoaMatKhau("CC-Manager#2026!"),
                HoTen = "Nguyễn Văn Quản Lý (Manager)",
                SoDienThoai = "0901 000 001",
                HoatDong = true
            };
            var uReception = new NguoiDung
            {
                TenDangNhap = "reception",
                Email = "reception@congchuahotel.vn",
                MatKhauMaHoa = HamTienIch.MaHoaMatKhau("CC-Staff#2026!"),
                HoTen = "Trần Ngọc Bảo Trân (Lễ tân)",
                SoDienThoai = "0902 111 222",
                HoatDong = true
            };
            var uCustomer = new NguoiDung
            {
                TenDangNhap = "khachhang",
                Email = "khachhang@congchuahotel.vn",
                MatKhauMaHoa = HamTienIch.MaHoaMatKhau("123456"),
                HoTen = "Nguyễn Minh Anh",
                SoDienThoai = "0912 345 678",
                HoatDong = true
            };
            db.NguoiDung.AddRange(uAdmin, uManager, uReception, uCustomer);
            db.SaveChanges();

            db.NguoiDungVaiTro.AddRange(
                new NguoiDungVaiTro { MaNguoiDung = uAdmin.MaNguoiDung, MaVaiTro = roleAdmin.MaVaiTro },
                new NguoiDungVaiTro { MaNguoiDung = uManager.MaNguoiDung, MaVaiTro = roleManager.MaVaiTro },
                new NguoiDungVaiTro { MaNguoiDung = uReception.MaNguoiDung, MaVaiTro = roleStaff.MaVaiTro },
                new NguoiDungVaiTro { MaNguoiDung = uCustomer.MaNguoiDung, MaVaiTro = roleCustomer.MaVaiTro }
            );

            // 3. Buildings & Floors
            var bA = new ToaNha { MaCode = "BLD-A", TenToaNha = "Tòa A — Lam River Wing", TongSoTang = 5, TenQuanLy = "Nguyễn Văn Quản Lý", MoTa = "Khu phòng hướng sông Lam và nhà hàng L'Orangerie" };
            var bB = new ToaNha { MaCode = "BLD-B", TenToaNha = "Tòa B — Công Chúa Suite Tower", TongSoTang = 8, TenQuanLy = "Trần Ngọc Bảo Trân", MoTa = "Khu hạng Suite cao cấp và Lam River Sky Lounge" };
            var bC = new ToaNha { MaCode = "BLD-C", TenToaNha = "Tòa C — Executive & Ballroom", TongSoTang = 6, TenQuanLy = "Lê Hoàng Khang", MoTa = "Khu phòng Executive và Đại sảnh Grand Ballroom" };
            var bD = new ToaNha { MaCode = "BLD-D", TenToaNha = "Khu D — Presidential Suites", TongSoTang = 2, TenQuanLy = "Phạm Nhật Minh", MoTa = "Phòng Tổng thống riêng biệt với quản gia 24/7" };
            db.ToaNha.AddRange(bA, bB, bC, bD);
            db.SaveChanges();

            var fA1 = new Tang { MaToaNha = bA.MaToaNha, SoTang = 1, TenTang = "Tầng 1 — Tòa A" };
            var fA2 = new Tang { MaToaNha = bA.MaToaNha, SoTang = 2, TenTang = "Tầng 2 — Tòa A" };
            var fB2 = new Tang { MaToaNha = bB.MaToaNha, SoTang = 2, TenTang = "Tầng 2 — Tòa B" };
            var fB3 = new Tang { MaToaNha = bB.MaToaNha, SoTang = 3, TenTang = "Tầng 3 — Tòa B" };
            var fC1 = new Tang { MaToaNha = bC.MaToaNha, SoTang = 1, TenTang = "Tầng 1 — Tòa C" };
            var fD1 = new Tang { MaToaNha = bD.MaToaNha, SoTang = 1, TenTang = "Tầng 1 — Khu D" };
            db.Tang.AddRange(fA1, fA2, fB2, fB3, fC1, fD1);
            db.SaveChanges();

            // 4. Room Types (100% synced with Cong-Chua/test)
            var rtDeluxe = new LoaiPhong
            {
                MaCode = "RT-DLX",
                TenLoaiPhong = "Deluxe King River View",
                PhanHang = "Deluxe",
                GiaCoBan = 3850000,
                GiaCuoiTuan = 4250000,
                DienTich = 42,
                SoNguoiLon = 2,
                SoTreEm = 1,
                LoaiGiuong = "1 giường King (2m × 2m)",
                HuongNhin = "Hướng sông Lam",
                MoTaNgan = "Tầm nhìn toàn cảnh dòng sông Lam thơ mộng, nội thất gỗ sồi tự nhiên và đá cẩm thạch màu be.",
                MoTa = "Sở hữu tầm nhìn toàn cảnh dòng sông Lam thơ mộng, phòng Deluxe King kết hợp hài hòa giữa nội thất gỗ sồi tự nhiên, đá cẩm thạch màu be và hệ thống cửa kính cách âm chuẩn quốc tế.",
                TienNghi = "Wi-Fi tốc độ cao, Smart TV 55 inch, Máy pha cà phê, Bồn tắm đá cẩm thạch, Két sắt điện tử, Điều hòa hai chiều",
                DuongDanAnh = "/assets/img/room-deluxe-king.jpg",
                NoiBat = true
            };
            var rtExec = new LoaiPhong
            {
                MaCode = "RT-EXE",
                TenLoaiPhong = "Executive Twin City View",
                PhanHang = "Executive",
                GiaCoBan = 4450000,
                GiaCuoiTuan = 4950000,
                DienTich = 48,
                SoNguoiLon = 3,
                SoTreEm = 1,
                LoaiGiuong = "2 giường đôi cao cấp",
                HuongNhin = "Hướng Đại lộ Lê Nin & TP. Vinh",
                MoTaNgan = "Không gian rộng rãi dành cho doanh nhân hoặc gia đình, đi kèm quyền lợi Executive Lounge.",
                MoTa = "Thiết kế tối ưu cho chuyến công tác và nghỉ dưỡng cao cấp với hai giường đôi êm ái, bàn làm việc lớn và tầm nhìn bao quát ánh đèn thành phố Vinh về đêm.",
                TienNghi = "Wi-Fi tốc độ cao, Quyền lợi Executive Lounge, Bồn tắm nằm, Smart TV 55 inch, Bàn làm việc tiêu chuẩn, Minibar tinh tuyển",
                DuongDanAnh = "/assets/img/room-executive-twin.jpg",
                NoiBat = true
            };
            var rtJunior = new LoaiPhong
            {
                MaCode = "RT-JNR",
                TenLoaiPhong = "Công Chúa Junior Suite",
                PhanHang = "Suite",
                GiaCoBan = 6900000,
                GiaCuoiTuan = 7600000,
                DienTich = 75,
                SoNguoiLon = 3,
                SoTreEm = 2,
                LoaiGiuong = "1 giường King + Phòng khách riêng",
                HuongNhin = "Ban công toàn cảnh sông Lam",
                MoTaNgan = "Phòng khách tách biệt, ban công riêng hướng sông Lam và dịch vụ trà chiều miễn phí mỗi ngày.",
                MoTa = "Trải nghiệm không gian nghỉ dưỡng thượng lưu với phòng khách tách biệt bằng hệ lam gỗ sồi, ban công đón nắng sớm bên dòng sông Lam và dịch vụ chuẩn bị phòng buổi tối.",
                TienNghi = "Phòng khách riêng, Ban công sông Lam, Trà chiều miễn phí, Bồn tắm đá tự nhiên, Máy pha Espresso, Quản gia hỗ trợ",
                DuongDanAnh = "/assets/img/room-junior-suite.jpg",
                NoiBat = true
            };
            var rtPres = new LoaiPhong
            {
                MaCode = "RT-PRS",
                TenLoaiPhong = "Presidential Suite",
                PhanHang = "Suite",
                GiaCoBan = 16500000,
                GiaCuoiTuan = 18500000,
                DienTich = 180,
                SoNguoiLon = 4,
                SoTreEm = 2,
                LoaiGiuong = "2 phòng ngủ Master + Đại sảnh tiếp khách",
                HuongNhin = "Toàn cảnh 270° Sông Lam & Thành phố",
                MoTaNgan = "Đỉnh cao xa hoa với phòng ăn riêng, quản gia 24/7 và dịch vụ xe sang đưa đón sân bay Vinh.",
                MoTa = "Không gian lưu trú biểu tượng dành cho nguyên thủ và khách VIP với trần cao hai tầng, phòng khách đại sảnh, phòng ăn riêng biệt, bồn tắm Jacuzzi và quản gia phục vụ 24/7.",
                TienNghi = "Quản gia riêng 24/7, Đưa đón sân bay Vinh bằng xe sang, Phòng ăn & bếp riêng, Jacuzzi toàn cảnh, Champagne chào mừng, Spa tại phòng",
                DuongDanAnh = "/assets/img/room-presidential-suite.jpg",
                NoiBat = true
            };
            db.LoaiPhong.AddRange(rtDeluxe, rtExec, rtJunior, rtPres);
            db.SaveChanges();

            // 5. Physical Rooms (16 rooms)
            var rooms = new[]
            {
                new Phong { SoPhong = "A-101", MaToaNha = bA.MaToaNha, MaTang = fA1.MaTang, MaLoaiPhong = rtDeluxe.MaLoaiPhong, TrangThai = "Available", NhanVienBuongPhong = "Phạm Thị Thu Hà" },
                new Phong { SoPhong = "A-102", MaToaNha = bA.MaToaNha, MaTang = fA1.MaTang, MaLoaiPhong = rtDeluxe.MaLoaiPhong, TrangThai = "Occupied", NhanVienBuongPhong = "Nguyễn Thị Mai" },
                new Phong { SoPhong = "A-103", MaToaNha = bA.MaToaNha, MaTang = fA1.MaTang, MaLoaiPhong = rtDeluxe.MaLoaiPhong, TrangThai = "Dirty", NhanVienBuongPhong = "Lê Thị Lan", GhiChu = "Khách vừa trả phòng 11:30" },
                new Phong { SoPhong = "A-104", MaToaNha = bA.MaToaNha, MaTang = fA1.MaTang, MaLoaiPhong = rtDeluxe.MaLoaiPhong, TrangThai = "Available", NhanVienBuongPhong = "Phạm Thị Thu Hà" },
                new Phong { SoPhong = "A-201", MaToaNha = bA.MaToaNha, MaTang = fA2.MaTang, MaLoaiPhong = rtDeluxe.MaLoaiPhong, TrangThai = "Reserved", NhanVienBuongPhong = "Phạm Thị Thu Hà" },
                new Phong { SoPhong = "A-202", MaToaNha = bA.MaToaNha, MaTang = fA2.MaTang, MaLoaiPhong = rtDeluxe.MaLoaiPhong, TrangThai = "Available", NhanVienBuongPhong = "Nguyễn Thị Mai" },
                new Phong { SoPhong = "C-101", MaToaNha = bC.MaToaNha, MaTang = fC1.MaTang, MaLoaiPhong = rtExec.MaLoaiPhong, TrangThai = "Available", NhanVienBuongPhong = "Lê Thị Lan" },
                new Phong { SoPhong = "C-102", MaToaNha = bC.MaToaNha, MaTang = fC1.MaTang, MaLoaiPhong = rtExec.MaLoaiPhong, TrangThai = "Occupied", NhanVienBuongPhong = "Nguyễn Thị Mai" },
                new Phong { SoPhong = "C-103", MaToaNha = bC.MaToaNha, MaTang = fC1.MaTang, MaLoaiPhong = rtExec.MaLoaiPhong, TrangThai = "Available", NhanVienBuongPhong = "Lê Thị Lan" },
                new Phong { SoPhong = "C-104", MaToaNha = bC.MaToaNha, MaTang = fC1.MaTang, MaLoaiPhong = rtExec.MaLoaiPhong, TrangThai = "Cleaning", NhanVienBuongPhong = "Phạm Thị Thu Hà" },
                new Phong { SoPhong = "B-201", MaToaNha = bB.MaToaNha, MaTang = fB2.MaTang, MaLoaiPhong = rtJunior.MaLoaiPhong, TrangThai = "Available", NhanVienBuongPhong = "Phạm Thị Thu Hà" },
                new Phong { SoPhong = "B-202", MaToaNha = bB.MaToaNha, MaTang = fB2.MaTang, MaLoaiPhong = rtJunior.MaLoaiPhong, TrangThai = "Occupied", NhanVienBuongPhong = "Nguyễn Thị Mai" },
                new Phong { SoPhong = "B-203", MaToaNha = bB.MaToaNha, MaTang = fB2.MaTang, MaLoaiPhong = rtJunior.MaLoaiPhong, TrangThai = "Maintenance", NhanVienBuongPhong = "Đặng Quốc Tuấn", GhiChu = "Bảo trì cảm biến điều hòa âm trần" },
                new Phong { SoPhong = "B-301", MaToaNha = bB.MaToaNha, MaTang = fB3.MaTang, MaLoaiPhong = rtJunior.MaLoaiPhong, TrangThai = "Available", NhanVienBuongPhong = "Lê Thị Lan" },
                new Phong { SoPhong = "D-VIP01", MaToaNha = bD.MaToaNha, MaTang = fD1.MaTang, MaLoaiPhong = rtPres.MaLoaiPhong, TrangThai = "Available", NhanVienBuongPhong = "Phạm Thị Thu Hà" },
                new Phong { SoPhong = "D-VIP02", MaToaNha = bD.MaToaNha, MaTang = fD1.MaTang, MaLoaiPhong = rtPres.MaLoaiPhong, TrangThai = "Reserved", NhanVienBuongPhong = "Phạm Thị Thu Hà" }
            };
            db.Phong.AddRange(rooms);
            db.SaveChanges();

            // 6. Services (100% synced with Cong-Chua/test)
            db.DichVu.AddRange(
                new DichVu { MaCode = "SV-DIN-01", TenDichVu = "L'Orangerie All-Day Dining", DanhMuc = "Dining", DonGia = 1250000, DonVi = "Khách", GioMoCua = "06:00 - 22:30", ViTri = "Tầng 1 — Tòa A", MoTa = "Nhà hàng ẩm thực Á – Âu đương đại và buffet sáng chuẩn 5 sao trong không gian ngập tràn ánh sáng tự nhiên.", DuongDanAnh = "/assets/img/dining-lorangerie.jpg" },
                new DichVu { MaCode = "SV-DIN-02", TenDichVu = "Imperial Cantonese Kitchen", DanhMuc = "Dining", DonGia = 1650000, DonVi = "Khách", GioMoCua = "11:00 - 22:00", ViTri = "Tầng 2 — Tòa A", MoTa = "Tinh hoa ẩm thực Quảng Đông và hải sản Cửa Lò cao cấp với hệ thống phòng ăn VIP riêng tư.", DuongDanAnh = "/assets/img/dining-cantonese.jpg" },
                new DichVu { MaCode = "SV-DIN-03", TenDichVu = "Lam River Sky Lounge", DanhMuc = "Dining", DonGia = 550000, DonVi = "Cocktail / Trà chiều", GioMoCua = "15:00 - 00:00", ViTri = "Tầng 18 — Tòa B", MoTa = "Sky bar tầng thượng tầm nhìn toàn cảnh sông Lam lung linh về đêm cùng bộ sưu tập rượu vang thượng hạng.", DuongDanAnh = "/assets/img/dining-sky-lounge.jpg" },
                new DichVu { MaCode = "SV-SPA-01", TenDichVu = "Công Chúa Spa & Trị liệu Thảo mộc", DanhMuc = "Spa", DonGia = 1450000, DonVi = "90 phút", GioMoCua = "09:00 - 22:00", ViTri = "Tầng 3 — Tòa A", MoTa = "Liệu trình massage đá nóng, tinh dầu thảo mộc tự nhiên và xông hơi khô/ướt phục hồi năng lượng.", DuongDanAnh = "/assets/img/facility-spa.jpg" },
                new DichVu { MaCode = "SV-WEL-01", TenDichVu = "Hồ bơi vô cực tầng thượng", DanhMuc = "Wellness", DonGia = 0, DonVi = "Miễn phí khách lưu trú", GioMoCua = "06:00 - 21:00", ViTri = "Tầng Thượng — Tòa A", MoTa = "Hồ bơi tràn viền nước ấm quanh năm hướng thẳng ra dòng sông Lam thơ mộng.", DuongDanAnh = "/assets/img/facility-infinity-pool.jpg" },
                new DichVu { MaCode = "SV-WEL-02", TenDichVu = "Phòng Gym 24/7 & Yoga", DanhMuc = "Wellness", DonGia = 0, DonVi = "Miễn phí khách lưu trú", GioMoCua = "Mở cửa 24/7", ViTri = "Tầng 4 — Tòa A", MoTa = "Trang bị máy tập Technogym hiện đại bậc nhất, tầm nhìn panorama cùng huấn luyện viên cá nhân theo yêu cầu.", DuongDanAnh = "/assets/img/facility-gym.jpg" },
                new DichVu { MaCode = "SV-EVT-01", TenDichVu = "Grand Ballroom Công Chúa", DanhMuc = "Events", DonGia = 45000000, DonVi = "Sự kiện / Nửa ngày", GioMoCua = "07:00 - 23:00", ViTri = "Tầng 2 — Tòa C", MoTa = "Đại sảnh không cột sức chứa 600 khách, màn hình LED 4K chuyên nghiệp cho hội nghị và tiệc cưới đẳng cấp.", DuongDanAnh = "/assets/img/facility-ballroom.jpg" }
            );

            // 7. Departments & Employees
            var dFo = new PhongBan { MaCode = "FO", TenPhongBan = "Tiền sảnh & Lễ tân", TruongPhong = "Trần Ngọc Bảo Trân", NganSachThang = 320000000, MoTa = "Đón tiếp, nhận trả phòng, Concierge 24/7" };
            var dHk = new PhongBan { MaCode = "HK", TenPhongBan = "Buồng phòng & Giặt là", TruongPhong = "Phạm Thị Thu Hà", NganSachThang = 280000000, MoTa = "Vệ sinh phòng nghỉ, kiểm định chất lượng 5 sao" };
            var dFb = new PhongBan { MaCode = "FB", TenPhongBan = "Ẩm thực & Nhà hàng (F&B)", TruongPhong = "Vũ Minh Châu", NganSachThang = 450000000, MoTa = "L'Orangerie, Imperial Cantonese, Sky Lounge & Tiệc" };
            var dEng = new PhongBan { MaCode = "ENG", TenPhongBan = "Kỹ thuật & Bảo trì", TruongPhong = "Đặng Quốc Tuấn", NganSachThang = 190000000, MoTa = "HVAC, điện nước, bảo trì tòa nhà" };
            var dFin = new PhongBan { MaCode = "FIN", TenPhongBan = "Tài chính & Kế toán", TruongPhong = "Bùi Thị Tuyết", NganSachThang = 165000000, MoTa = "Kế toán tổng hợp, thu ngân, đối soát" };
            var dHr = new PhongBan { MaCode = "HR", TenPhongBan = "Hành chính & Nhân sự", TruongPhong = "Nguyễn Văn Quản Lý", NganSachThang = 210000000, MoTa = "Tuyển dụng, đào tạo chuẩn 5 sao & an ninh" };
            db.PhongBan.AddRange(dFo, dHk, dFb, dEng, dFin, dHr);
            db.SaveChanges();

            db.NhanVien.AddRange(
                new NhanVien { MaCode = "NV-001", HoTen = "Nguyễn Văn Quản Lý", MaPhongBan = dHr.MaPhongBan, ChucVu = "Tổng Quản Lý (GM)", Email = "gm@congchuahotel.vn", SoDienThoai = "0901 000 001", DiaChi = "Phường Hưng Phúc, TP. Vinh", LuongCoBan = 55000000, NgayVaoLam = new DateTime(2022, 1, 15) },
                new NhanVien { MaCode = "NV-002", HoTen = "Trần Ngọc Bảo Trân", MaPhongBan = dFo.MaPhongBan, ChucVu = "Trưởng bộ phận Lễ tân", Email = "reception@congchuahotel.vn", SoDienThoai = "0902 111 222", DiaChi = "Phường Lê Mao, TP. Vinh", LuongCoBan = 26000000, NgayVaoLam = new DateTime(2022, 6, 10) },
                new NhanVien { MaCode = "NV-003", HoTen = "Phạm Thị Thu Hà", MaPhongBan = dHk.MaPhongBan, ChucVu = "Giám sát trưởng Buồng phòng", Email = "housekeeping@congchuahotel.vn", SoDienThoai = "0903 222 333", DiaChi = "Phường Hà Huy Tập, TP. Vinh", LuongCoBan = 21000000, NgayVaoLam = new DateTime(2023, 2, 1) },
                new NhanVien { MaCode = "NV-004", HoTen = "Vũ Minh Châu", MaPhongBan = dFb.MaPhongBan, ChucVu = "Giám đốc Ẩm thực (F&B)", Email = "restaurant@congchuahotel.vn", SoDienThoai = "0905 444 555", DiaChi = "Phường Trường Thi, TP. Vinh", LuongCoBan = 34000000, NgayVaoLam = new DateTime(2022, 8, 20) },
                new NhanVien { MaCode = "NV-005", HoTen = "Đặng Quốc Tuấn", MaPhongBan = dEng.MaPhongBan, ChucVu = "Kỹ sư trưởng", Email = "engineering@congchuahotel.vn", SoDienThoai = "0904 333 444", DiaChi = "Phường Bến Thủy, TP. Vinh", LuongCoBan = 29000000, NgayVaoLam = new DateTime(2022, 9, 5) },
                new NhanVien { MaCode = "NV-006", HoTen = "Bùi Thị Tuyết", MaPhongBan = dFin.MaPhongBan, ChucVu = "Kế toán trưởng", Email = "accountant@congchuahotel.vn", SoDienThoai = "0906 555 666", DiaChi = "Phường Hưng Bình, TP. Vinh", LuongCoBan = 31000000, NgayVaoLam = new DateTime(2023, 1, 12) }
            );

            // 8. Suppliers & Inventory
            var sup1 = new NhaCungCap { MaCode = "NCC-01", TenNhaCungCap = "Công ty Amenities Khách sạn 5★ Việt", DanhMuc = "Đồ dùng buồng phòng", NguoiLienHe = "Lê Minh Hoàng", SoDienThoai = "0988 123 456", Email = "sales@amenitiesviet.vn", DiaChi = "TP. Vinh, Nghệ An" };
            var sup2 = new NhaCungCap { MaCode = "NCC-02", TenNhaCungCap = "Hải sản Tươi sống Cửa Lò Premium", DanhMuc = "Thực phẩm & Bếp", NguoiLienHe = "Nguyễn Thanh Hải", SoDienThoai = "0977 234 567", Email = "order@haisancualo.vn", DiaChi = "Thị xã Cửa Lò, Nghệ An" };
            var sup3 = new NhaCungCap { MaCode = "NCC-03", TenNhaCungCap = "Vang & Đồ uống Nhập khẩu Đông Dương", DanhMuc = "Đồ uống & Bar", NguoiLienHe = "Trần Hoàng Anh", SoDienThoai = "0966 345 678", Email = "vip@wineindochine.vn", DiaChi = "Hà Nội" };
            db.NhaCungCap.AddRange(sup1, sup2, sup3);
            db.SaveChanges();

            db.KhoVatTu.AddRange(
                new KhoVatTu { MaSku = "AMN-001", TenVatTu = "Bộ Amenities hữu cơ cao cấp Công Chúa", DanhMuc = "Buồng phòng", DonVi = "Bộ", SoLuongTon = 420, TonToiThieu = 100, DonGiaNhap = 42000, MaNhaCungCap = sup1.MaNhaCungCap },
                new KhoVatTu { MaSku = "LIN-002", TenVatTu = "Khăn tắm Cotton Ai Cập 600gsm", DanhMuc = "Buồng phòng", DonVi = "Chiếc", SoLuongTon = 180, TonToiThieu = 60, DonGiaNhap = 185000, MaNhaCungCap = sup1.MaNhaCungCap },
                new KhoVatTu { MaSku = "FB-003", TenVatTu = "Tôm hùm biển Cửa Lò loại 1", DanhMuc = "Bếp chính", DonVi = "Kg", SoLuongTon = 18, TonToiThieu = 25, DonGiaNhap = 1150000, MaNhaCungCap = sup2.MaNhaCungCap },
                new KhoVatTu { MaSku = "BAR-004", TenVatTu = "Champagne Moët & Chandon Impérial", DanhMuc = "Sky Lounge", DonVi = "Chai", SoLuongTon = 32, TonToiThieu = 15, DonGiaNhap = 1450000, MaNhaCungCap = sup3.MaNhaCungCap },
                new KhoVatTu { MaSku = "SPA-005", TenVatTu = "Tinh dầu sả chanh & trầm hương nguyên chất", DanhMuc = "Công Chúa Spa", DonVi = "Lọ 100ml", SoLuongTon = 12, TonToiThieu = 20, DonGiaNhap = 320000, MaNhaCungCap = sup1.MaNhaCungCap }
            );

            // 9. Guests & Sample Bookings + Invoices + Payments
            var g1 = new KhachHang { MaNguoiDung = uCustomer.MaNguoiDung, HoTen = "Nguyễn Minh Anh", Email = "khachhang@congchuahotel.vn", SoDienThoai = "0912 345 678", SoGiayTo = "040196001234", QuocTich = "Việt Nam", DiaChi = "TP. Hà Nội", HangThanhVien = "Platinum", DiemTichLuy = 18500, SoThich = "Tầng cao hướng sông Lam, thêm gối lông vũ" };
            var g2 = new KhachHang { HoTen = "Phạm Nhật Minh Quân", Email = "minhquan@luxury.vn", SoDienThoai = "0909 112 233", SoGiayTo = "079095001122", QuocTich = "Việt Nam", DiaChi = "TP. Hồ Chí Minh", HangThanhVien = "Gold", DiemTichLuy = 9400, SoThich = "Bữa sáng sớm 06:30, phòng yên tĩnh" };
            var g3 = new KhachHang { HoTen = "Alexander Wright", Email = "a.wright@londonmail.co.uk", SoDienThoai = "+44 7700 900077", SoGiayTo = "UK8892011", QuocTich = "Anh Quốc", DiaChi = "London, UK", HangThanhVien = "Gold", DiemTichLuy = 7200, SoThich = "Đưa đón sân bay Vinh" };
            var g4 = new KhachHang { HoTen = "Lê Hoàng Bảo Ngọc", Email = "baongoc@gmail.com", SoDienThoai = "0918 668 899", SoGiayTo = "040198005566", QuocTich = "Việt Nam", DiaChi = "Đà Nẵng", HangThanhVien = "Silver", DiemTichLuy = 4100, SoThich = "Hoa tươi chào mừng" };
            db.KhachHang.AddRange(g1, g2, g3, g4);
            db.SaveChanges();

            var bk1 = new DatPhong
            {
                MaCode = "CC-20261201-1001",
                MaKhachHang = g1.MaKhachHang,
                NgayNhanPhong = DateTime.Today.AddDays(-1),
                NgayTraPhong = DateTime.Today.AddDays(2),
                SoNguoiLon = 2, SoTreEm = 0,
                TamTinh = 11550000, TienThue = 1155000, TongTien = 12705000, TienCoc = 5000000,
                TrangThai = "CheckedIn", NguonDat = "Website Trực tiếp", PhuongThucThanhToan = "Chuyển khoản QR",
                YeuCauDacBiet = "Nhận phòng tầng cao nhìn thẳng ra sông Lam"
            };
            var bk2 = new DatPhong
            {
                MaCode = "CC-20261201-1002",
                MaKhachHang = g2.MaKhachHang,
                NgayNhanPhong = DateTime.Today,
                NgayTraPhong = DateTime.Today.AddDays(3),
                SoNguoiLon = 2, SoTreEm = 1,
                TamTinh = 20700000, TienThue = 2070000, TongTien = 22770000, TienCoc = 22770000,
                TrangThai = "CheckedIn", NguonDat = "Khách đoàn doanh nghiệp", PhuongThucThanhToan = "Thẻ tín dụng",
                YeuCauDacBiet = "Đặt thêm 1 suất Spa buổi chiều"
            };
            var bk3 = new DatPhong
            {
                MaCode = "CC-20261202-1003",
                MaKhachHang = g3.MaKhachHang,
                NgayNhanPhong = DateTime.Today.AddDays(2),
                NgayTraPhong = DateTime.Today.AddDays(5),
                SoNguoiLon = 2, SoTreEm = 0,
                TamTinh = 13350000, TienThue = 1335000, TongTien = 14685000, TienCoc = 4000000,
                TrangThai = "Confirmed", NguonDat = "Website Trực tiếp", PhuongThucThanhToan = "Thanh toán tại khách sạn",
                YeuCauDacBiet = "Đón sân bay Vinh chuyến 14:30"
            };
            var bk4 = new DatPhong
            {
                MaCode = "CC-20261202-1004",
                MaKhachHang = g4.MaKhachHang,
                NgayNhanPhong = DateTime.Today.AddDays(4),
                NgayTraPhong = DateTime.Today.AddDays(6),
                SoNguoiLon = 2, SoTreEm = 0,
                TamTinh = 7700000, TienThue = 770000, TongTien = 8470000, TienCoc = 0,
                TrangThai = "Pending", NguonDat = "Website Trực tiếp", PhuongThucThanhToan = "Thanh toán tại khách sạn",
                YeuCauDacBiet = "Kỷ niệm ngày cưới, nhờ trang trí hoa tươi"
            };
            db.DatPhong.AddRange(bk1, bk2, bk3, bk4);
            db.SaveChanges();

            db.ChiTietDatPhong.AddRange(
                new ChiTietDatPhong { MaDatPhong = bk1.MaDatPhong, MaLoaiPhong = rtDeluxe.MaLoaiPhong, MaPhong = rooms[1].MaPhong, SoLuong = 1, SoDem = 3, DonGia = 3850000, ThanhTien = 11550000 },
                new ChiTietDatPhong { MaDatPhong = bk2.MaDatPhong, MaLoaiPhong = rtJunior.MaLoaiPhong, MaPhong = rooms[11].MaPhong, SoLuong = 1, SoDem = 3, DonGia = 6900000, ThanhTien = 20700000 },
                new ChiTietDatPhong { MaDatPhong = bk3.MaDatPhong, MaLoaiPhong = rtExec.MaLoaiPhong, MaPhong = rooms[7].MaPhong, SoLuong = 1, SoDem = 3, DonGia = 4450000, ThanhTien = 13350000 },
                new ChiTietDatPhong { MaDatPhong = bk4.MaDatPhong, MaLoaiPhong = rtDeluxe.MaLoaiPhong, SoLuong = 1, SoDem = 2, DonGia = 3850000, ThanhTien = 7700000 }
            );

            var inv1 = new HoaDon { MaCode = "HD-202612-1001", MaDatPhong = bk1.MaDatPhong, TienPhong = 11550000, TienDichVu = 1450000, TienThue = 1300000, TongTien = 14300000, DaThanhToan = 5000000, TrangThai = "Partial" };
            var inv2 = new HoaDon { MaCode = "HD-202612-1002", MaDatPhong = bk2.MaDatPhong, TienPhong = 20700000, TienDichVu = 2500000, TienThue = 2320000, TongTien = 25520000, DaThanhToan = 25520000, TrangThai = "Paid" };
            var inv3 = new HoaDon { MaCode = "HD-202612-1003", MaDatPhong = bk3.MaDatPhong, TienPhong = 13350000, TienDichVu = 0, TienThue = 1335000, TongTien = 14685000, DaThanhToan = 4000000, TrangThai = "Partial" };
            db.HoaDon.AddRange(inv1, inv2, inv3);
            db.SaveChanges();

            db.ThanhToan.AddRange(
                new ThanhToan { MaHoaDon = inv1.MaHoaDon, SoTien = 5000000, PhuongThuc = "Chuyển khoản QR", MaGiaoDich = "QR-VCB-9901", GhiChu = "Đặt cọc giữ phòng" },
                new ThanhToan { MaHoaDon = inv2.MaHoaDon, SoTien = 25520000, PhuongThuc = "Thẻ tín dụng Visa", MaGiaoDich = "POS-VISA-8812", GhiChu = "Thanh toán toàn bộ hóa đơn" },
                new ThanhToan { MaHoaDon = inv3.MaHoaDon, SoTien = 4000000, PhuongThuc = "Chuyển khoản QR", MaGiaoDich = "QR-TCB-7745", GhiChu = "Cọc xác nhận phòng" }
            );

            // 10. Reviews, News, Offers, Housekeeping, Maintenance, RestaurantOrders, Settings
            db.DanhGia.AddRange(
                new DanhGia { TenKhach = "Trần Minh Quân", DiaDiem = "Hà Nội", DiemDanhGia = 5, PhongDaO = "Deluxe King River View", BinhLuan = "Phòng nhìn thẳng ra sông Lam tuyệt đẹp, nội thất gỗ sồi sang trọng và nhân viên lễ tân đón tiếp vô cùng tinh tế.", NgayTao = DateTime.Today.AddDays(-12) },
                new DanhGia { TenKhach = "Nguyễn Thảo Vy", DiaDiem = "TP. Hồ Chí Minh", DiemDanhGia = 5, PhongDaO = "Công Chúa Junior Suite", BinhLuan = "Bữa sáng tại L'Orangerie rất phong phú, hồ bơi vô cực ngắm hoàng hôn và Công Chúa Spa thật sự thư giãn.", NgayTao = DateTime.Today.AddDays(-8) },
                new DanhGia { TenKhach = "Lê Hoàng Nam", DiaDiem = "Đà Nẵng", DiemDanhGia = 5, PhongDaO = "Executive Twin City View", BinhLuan = "Không gian hội nghị Grand Ballroom chuyên nghiệp, âm thanh chuẩn và đội ngũ hỗ trợ phản hồi cực kỳ nhanh chóng.", NgayTao = DateTime.Today.AddDays(-5) },
                new DanhGia { TenKhach = "David Miller", DiaDiem = "Singapore", DiemDanhGia = 5, PhongDaO = "Presidential Suite", BinhLuan = "An unforgettable 5-star sanctuary by the Lam River. Exceptional butler service and exquisite Cantonese dining.", NgayTao = DateTime.Today.AddDays(-2) }
            );

            db.TinTuc.AddRange(
                new TinTuc { TieuDe = "Khám phá vẻ đẹp bình minh trên dòng sông Lam từ ban công Công Chúa", DanhMuc = "Điểm đến", TomTat = "Trải nghiệm khoảnh khắc sương mai tan dần trên mặt nước sông Lam và hành trình văn hóa đặc sắc xứ Nghệ.", NoiDung = "Từ ban công các hạng phòng hướng sông tại Khách sạn Công Chúa, du khách có thể thu trọn vẻ đẹp thơ mộng của dòng sông Lam hiền hòa vào lúc bình minh. Chỉ cách bãi biển Cửa Lò 20 phút di chuyển và liền kề các di tích văn hóa lịch sử xứ Nghệ, Công Chúa là điểm dừng chân lý tưởng cho mọi hành trình khám phá miền Trung.", DuongDanAnh = "/assets/img/blog-lam-river.jpg", NgayDang = DateTime.Today.AddDays(-10) },
                new TinTuc { TieuDe = "Thực đơn mùa đông thượng hạng tại nhà hàng L'Orangerie", DanhMuc = "Ẩm thực", TomTat = "Bếp trưởng ra mắt thực đơn 6 món kết hợp hải sản Cửa Lò cùng kỹ thuật ẩm thực Pháp đương đại.", NoiDung = "Mùa đông năm nay, nhà hàng L'Orangerie All-Day Dining giới thiệu bộ thực đơn tinh tuyển kết hợp tôm hùm biển Cửa Lò, thăn bò Wagyu nướng đá và vang đỏ Bordeaux tuyển chọn trong không gian ngập tràn ánh nến ấm cúng.", DuongDanAnh = "/assets/img/dining-cantonese.jpg", NgayDang = DateTime.Today.AddDays(-6) },
                new TinTuc { TieuDe = "Xu hướng tiệc cưới tối giản sang trọng tại Grand Ballroom", DanhMuc = "Sự kiện", TomTat = "Không gian sảnh tiệc không cột với ánh sáng vàng champagne và hoa tươi nghệ thuật cho ngày trọng đại.", NoiDung = "Grand Ballroom Khách sạn Công Chúa mang đến giải pháp tổ chức tiệc cưới và hội nghị chuẩn 5 sao với sức chứa lên tới 600 khách, màn hình LED 4K sắc nét và đội ngũ chuyên gia sự kiện đồng hành trọn gói.", DuongDanAnh = "/assets/img/facility-ballroom.jpg", NgayDang = DateTime.Today.AddDays(-3) }
            );

            db.UuDai.AddRange(
                new UuDai { TieuDe = "Kỳ Nghỉ Cuối Tuần Trọn Vẹn", MaKhuyenMai = "CC-WEEKEND", Nhan = "Giảm 20%", GiaTu = 3850000, TomTat = "Nghỉ dưỡng 2 đêm cuối tuần tặng kèm bữa sáng L'Orangerie, trà chiều Sông Lam và trả phòng muộn đến 15:00.", ChiTiet = "Áp dụng cho các đặt phòng từ Thứ 6 đến Chủ Nhật. Bao gồm bữa sáng buffet cho 2 khách, 1 set trà chiều tại Lam River Sky Lounge, miễn phí hồ bơi vô cực & Gym 24/7, cùng ưu đãi giảm 15% tại Công Chúa Spa.", DuongDanAnh = "/assets/img/offer-weekend.jpg", HanSuDung = DateTime.Today.AddMonths(3) },
                new UuDai { TieuDe = "Đêm Tiệc Á – Âu & Thư Giãn Spa", MaKhuyenMai = "CC-ROMANCE", Nhan = "Gói Cặp Đôi", GiaTu = 5200000, TomTat = "Trải nghiệm bữa tối 4 món dưới ánh nến tại Sky Lounge kết hợp 60 phút trị liệu đá nóng tại Công Chúa Spa.", ChiTiet = "Gói nghỉ dưỡng lãng mạn bao gồm 1 đêm phòng Deluxe King River View, trang trí hoa hồng & rượu vang chào mừng, bữa tối Fine Dining cho 2 người và liệu trình thư giãn toàn thân tại Công Chúa Spa.", DuongDanAnh = "/assets/img/dining-sky-lounge.jpg", HanSuDung = DateTime.Today.AddMonths(2) },
                new UuDai { TieuDe = "Ưu đãi Hội nghị & Sự kiện Doanh nghiệp", MaKhuyenMai = "CC-MICE", Nhan = "Doanh nghiệp", GiaTu = 1250000, TomTat = "Gói hội nghị trọn gói tại Grand Ballroom kèm tiệc trà sáng/chiều và ưu đãi giá phòng cho khách đoàn.", ChiTiet = "Dành cho đoàn từ 30 khách trở lên: miễn phí màn hình LED 4K, hệ thống âm thanh hội thảo chuẩn quốc tế, 2 tiệc trà tea-break cao cấp và ưu đãi 25% giá phòng lưu trú cho đại biểu.", DuongDanAnh = "/assets/img/facility-ballroom.jpg", HanSuDung = DateTime.Today.AddMonths(6) }
            );

            db.CongViecBuongPhong.AddRange(
                new CongViecBuongPhong { MaPhong = rooms[2].MaPhong, NhanVienPhuTrach = "Lê Thị Lan", LoaiCongViec = "Dọn trả phòng", DoUuTien = "Khẩn cấp", TrangThai = "Chờ dọn", GhiChu = "Khách mới nhận phòng lúc 14:00" },
                new CongViecBuongPhong { MaPhong = rooms[9].MaPhong, NhanVienPhuTrach = "Phạm Thị Thu Hà", LoaiCongViec = "Tổng vệ sinh 5★", DoUuTien = "Cao", TrangThai = "Đang dọn", GhiChu = "Thay toàn bộ ga trải giường và bổ sung minibar" }
            );

            db.YeuCauBaoTri.AddRange(
                new YeuCauBaoTri { MaPhong = rooms[12].MaPhong, TieuDe = "Thay cảm biến nhiệt độ điều hòa âm trần phòng B-203", MoTa = "Điều hòa làm lạnh không đều khi chỉnh dưới 22°C", DoUuTien = "Khẩn cấp", TrangThai = "Đang xử lý", NguoiXuLy = "Đặng Quốc Tuấn" },
                new YeuCauBaoTri { MaPhong = rooms[0].MaPhong, TieuDe = "Kiểm tra khóa từ cửa ban công A-101", MoTa = "Bảo dưỡng định kỳ trước khi đón khách VIP", DoUuTien = "Thấp", TrangThai = "Hoàn thành", NguoiXuLy = "Đặng Quốc Tuấn", NgayHoanThanh = DateTime.Now.AddHours(-3) }
            );

            db.DonNhaHang.AddRange(
                new DonNhaHang { TenDiaDiem = "L'Orangerie All-Day Dining", TenKhach = "Nguyễn Minh Anh", SoDienThoai = "0912 345 678", BanHoacPhong = "Bàn T-02", ThoiGianDat = DateTime.Today.AddHours(19), SoKhach = 2, DanhSachMon = "Thăn bò Wagyu nướng đá ×1, Tôm hùm Cửa Lò sốt Truffle ×1", TongTien = 4250000, TrangThai = "Đã xác nhận" },
                new DonNhaHang { TenDiaDiem = "Lam River Sky Lounge", TenKhach = "Phạm Nhật Minh Quân", SoDienThoai = "0909 112 233", BanHoacPhong = "Bàn S-04", ThoiGianDat = DateTime.Today.AddHours(20).AddMinutes(30), SoKhach = 4, DanhSachMon = "Set Trà chiều Sông Lam ×2, Champagne Moët ×1", TongTien = 4600000, TrangThai = "Đang phục vụ" }
            );

            db.CaiDatKhachSan.AddRange(
                new CaiDatKhachSan { Khoa = "HotelName", Nhan = "Tên khách sạn", GiaTri = "Khách sạn Công Chúa 5★" },
                new CaiDatKhachSan { Khoa = "Address", Nhan = "Địa chỉ", GiaTri = "Đại lộ Lê Nin, TP. Vinh, Nghệ An" },
                new CaiDatKhachSan { Khoa = "Hotline", Nhan = "Hotline đặt phòng 24/7", GiaTri = "+84 238 388 9999" },
                new CaiDatKhachSan { Khoa = "Email", Nhan = "Email liên hệ", GiaTri = "reservations@congchuahotel.vn" },
                new CaiDatKhachSan { Khoa = "CheckInTime", Nhan = "Giờ nhận phòng tiêu chuẩn", GiaTri = "14:00" },
                new CaiDatKhachSan { Khoa = "CheckOutTime", Nhan = "Giờ trả phòng tiêu chuẩn", GiaTri = "12:00" },
                new CaiDatKhachSan { Khoa = "VatRate", Nhan = "Thuế VAT & Phí dịch vụ (%)", GiaTri = "10" }
            );

            db.SaveChanges();
        }

        private static void DamBaoBangTroChuyenTonTai(CongChuaContext db)
        {
            if (!db.Database.IsSqlServer()) return;
            try
            {
                db.Database.ExecuteSqlRaw(@"
IF OBJECT_ID(N'[dbo].[PhienTroChuyen]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PhienTroChuyen] (
        [MaPhien] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [MaPhienCode] NVARCHAR(64) NOT NULL,
        [MaNguoiDung] INT NULL,
        [TenKhach] NVARCHAR(120) NOT NULL,
        [EmailKhach] NVARCHAR(150) NULL,
        [SoDienThoai] NVARCHAR(30) NULL,
        [TrangThai] NVARCHAR(30) NOT NULL DEFAULT N'BotHandling',
        [LyDoChuyenQuanLy] NVARCHAR(255) NULL,
        [MaQuanLyPhuTrach] INT NULL,
        [TinNhanCuoi] NVARCHAR(300) NULL,
        [ChuaDocQuanLy] INT NOT NULL DEFAULT 0,
        [NgayTao] DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [NgayCapNhat] DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [NgayChuyenQuanLy] DATETIME2 NULL,
        [NgayDong] DATETIME2 NULL,
        CONSTRAINT [FK_PhienTroChuyen_NguoiDung] FOREIGN KEY ([MaNguoiDung]) REFERENCES [dbo].[NguoiDung] ([MaNguoiDung]),
        CONSTRAINT [FK_PhienTroChuyen_QuanLy] FOREIGN KEY ([MaQuanLyPhuTrach]) REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
    );
    CREATE UNIQUE INDEX [IX_PhienTroChuyen_MaPhienCode] ON [dbo].[PhienTroChuyen] ([MaPhienCode]);
    CREATE INDEX [IX_PhienTroChuyen_TrangThai] ON [dbo].[PhienTroChuyen] ([TrangThai]);
END

IF OBJECT_ID(N'[dbo].[TinNhanTroChuyen]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TinNhanTroChuyen] (
        [MaTinNhan] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [MaPhien] INT NOT NULL,
        [VaiTroNguoiGui] NVARCHAR(20) NOT NULL,
        [TenNguoiGui] NVARCHAR(120) NOT NULL,
        [NoiDung] NVARCHAR(MAX) NOT NULL,
        [LaYeuCauGapQuanLy] BIT NOT NULL DEFAULT 0,
        [NgayGui] DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT [FK_TinNhanTroChuyen_PhienTroChuyen] FOREIGN KEY ([MaPhien]) REFERENCES [dbo].[PhienTroChuyen] ([MaPhien]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_TinNhanTroChuyen_MaPhien] ON [dbo].[TinNhanTroChuyen] ([MaPhien]);
END");
            }
            catch
            {
                // Bỏ qua nếu CSDL không hỗ trợ hoặc bảng đã tồn tại
            }
        }
    }
}
