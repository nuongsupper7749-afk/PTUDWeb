using CongChua.Utilities;
using Microsoft.EntityFrameworkCore;

namespace CongChua.Models
{
    public static class DbInitializer
    {
        public static void Seed(CongChuaHotelContext db)
        {
            db.Database.EnsureCreated();
            EnsureChatTablesExist(db);

            if (db.RoomTypes.Any())
            {
                // Bổ sung tài khoản Manager mẫu nếu CSDL đã tồn tại trước đó
                var mgrRole = db.Roles.FirstOrDefault(r => r.Name == "Manager");
                if (mgrRole != null && !db.Users.Any(u => u.Email == "manager@congchuahotel.vn"))
                {
                    var uMgr = new User
                    {
                        Username = "manager",
                        Email = "manager@congchuahotel.vn",
                        PasswordHash = Function.HashPassword("CC-Manager#2026!"),
                        FullName = "Nguyễn Văn Quản Lý (Manager)",
                        Phone = "0901 000 001",
                        IsActive = true
                    };
                    db.Users.Add(uMgr);
                    db.SaveChanges();
                    db.UserRoles.Add(new UserRole { UserId = uMgr.UserId, RoleId = mgrRole.RoleId });
                    db.SaveChanges();
                }
                return;
            }

            // 1. Roles & Permissions
            var roleAdmin = new Role { Name = "Admin", Description = "Quản trị tối cao toàn hệ thống Công Chúa HMS" };
            var roleManager = new Role { Name = "Manager", Description = "Ban Giám đốc & Trưởng bộ phận vận hành" };
            var roleStaff = new Role { Name = "Staff", Description = "Nhân viên Lễ tân, Buồng phòng, Nhà hàng, Kỹ thuật" };
            var roleCustomer = new Role { Name = "Customer", Description = "Khách hàng hội viên website Công Chúa" };
            db.Roles.AddRange(roleAdmin, roleManager, roleStaff, roleCustomer);

            var perms = new[]
            {
                new Permission { Code = "ROOMS_MANAGE", Name = "Quản lý phòng & hạng phòng", Module = "Lưu trú" },
                new Permission { Code = "BOOKINGS_MANAGE", Name = "Xác nhận, Check-in, Check-out đơn đặt", Module = "Lưu trú" },
                new Permission { Code = "FINANCE_MANAGE", Name = "Hóa đơn, thanh toán & doanh thu", Module = "Tài chính" },
                new Permission { Code = "HR_MANAGE", Name = "Quản trị nhân sự & bộ phận", Module = "Nhân sự" },
                new Permission { Code = "INVENTORY_MANAGE", Name = "Kho vật tư & nhà cung cấp", Module = "Kho" },
                new Permission { Code = "SYSTEM_ADMIN", Name = "Quản trị tài khoản, RBAC & cài đặt", Module = "Hệ thống" }
            };
            db.Permissions.AddRange(perms);
            db.SaveChanges();

            foreach (var p in perms)
            {
                db.RolePermissions.Add(new RolePermission { RoleId = roleAdmin.RoleId, PermissionId = p.PermissionId });
                if (p.Code != "SYSTEM_ADMIN")
                    db.RolePermissions.Add(new RolePermission { RoleId = roleManager.RoleId, PermissionId = p.PermissionId });
            }
            db.RolePermissions.Add(new RolePermission { RoleId = roleStaff.RoleId, PermissionId = perms[1].PermissionId });

            // 2. Users (Admin, Manager, Staff, Customer)
            var uAdmin = new User
            {
                Username = "admin",
                Email = "admin@congchuahotel.vn",
                PasswordHash = Function.HashPassword("CC-Admin#2026!"),
                FullName = "Quản trị viên Công Chúa",
                Phone = "0238 388 9999",
                IsActive = true
            };
            var uManager = new User
            {
                Username = "manager",
                Email = "manager@congchuahotel.vn",
                PasswordHash = Function.HashPassword("CC-Manager#2026!"),
                FullName = "Nguyễn Văn Quản Lý (Manager)",
                Phone = "0901 000 001",
                IsActive = true
            };
            var uReception = new User
            {
                Username = "reception",
                Email = "reception@congchuahotel.vn",
                PasswordHash = Function.HashPassword("CC-Staff#2026!"),
                FullName = "Trần Ngọc Bảo Trân (Lễ tân)",
                Phone = "0902 111 222",
                IsActive = true
            };
            var uCustomer = new User
            {
                Username = "khachhang",
                Email = "khachhang@congchuahotel.vn",
                PasswordHash = Function.HashPassword("123456"),
                FullName = "Nguyễn Minh Anh",
                Phone = "0912 345 678",
                IsActive = true
            };
            db.Users.AddRange(uAdmin, uManager, uReception, uCustomer);
            db.SaveChanges();

            db.UserRoles.AddRange(
                new UserRole { UserId = uAdmin.UserId, RoleId = roleAdmin.RoleId },
                new UserRole { UserId = uManager.UserId, RoleId = roleManager.RoleId },
                new UserRole { UserId = uReception.UserId, RoleId = roleStaff.RoleId },
                new UserRole { UserId = uCustomer.UserId, RoleId = roleCustomer.RoleId }
            );

            // 3. Buildings & Floors
            var bA = new Building { Code = "BLD-A", Name = "Tòa A — Lam River Wing", TotalFloors = 5, ManagerName = "Nguyễn Văn Quản Lý", Description = "Khu phòng hướng sông Lam và nhà hàng L'Orangerie" };
            var bB = new Building { Code = "BLD-B", Name = "Tòa B — Công Chúa Suite Tower", TotalFloors = 8, ManagerName = "Trần Ngọc Bảo Trân", Description = "Khu hạng Suite cao cấp và Lam River Sky Lounge" };
            var bC = new Building { Code = "BLD-C", Name = "Tòa C — Executive & Ballroom", TotalFloors = 6, ManagerName = "Lê Hoàng Khang", Description = "Khu phòng Executive và Đại sảnh Grand Ballroom" };
            var bD = new Building { Code = "BLD-D", Name = "Khu D — Presidential Suites", TotalFloors = 2, ManagerName = "Phạm Nhật Minh", Description = "Phòng Tổng thống riêng biệt với quản gia 24/7" };
            db.Buildings.AddRange(bA, bB, bC, bD);
            db.SaveChanges();

            var fA1 = new Floor { BuildingId = bA.BuildingId, FloorNumber = 1, Name = "Tầng 1 — Tòa A" };
            var fA2 = new Floor { BuildingId = bA.BuildingId, FloorNumber = 2, Name = "Tầng 2 — Tòa A" };
            var fB2 = new Floor { BuildingId = bB.BuildingId, FloorNumber = 2, Name = "Tầng 2 — Tòa B" };
            var fB3 = new Floor { BuildingId = bB.BuildingId, FloorNumber = 3, Name = "Tầng 3 — Tòa B" };
            var fC1 = new Floor { BuildingId = bC.BuildingId, FloorNumber = 1, Name = "Tầng 1 — Tòa C" };
            var fD1 = new Floor { BuildingId = bD.BuildingId, FloorNumber = 1, Name = "Tầng 1 — Khu D" };
            db.Floors.AddRange(fA1, fA2, fB2, fB3, fC1, fD1);
            db.SaveChanges();

            // 4. Room Types (100% synced with Cong-Chua/test)
            var rtDeluxe = new RoomType
            {
                Code = "RT-DLX",
                Name = "Deluxe King River View",
                Category = "Deluxe",
                BasePrice = 3850000,
                WeekendPrice = 4250000,
                AreaSqm = 42,
                MaxAdults = 2,
                MaxChildren = 1,
                BedType = "1 giường King (2m × 2m)",
                ViewType = "Hướng sông Lam",
                ShortDescription = "Tầm nhìn toàn cảnh dòng sông Lam thơ mộng, nội thất gỗ sồi tự nhiên và đá cẩm thạch màu be.",
                Description = "Sở hữu tầm nhìn toàn cảnh dòng sông Lam thơ mộng, phòng Deluxe King kết hợp hài hòa giữa nội thất gỗ sồi tự nhiên, đá cẩm thạch màu be và hệ thống cửa kính cách âm chuẩn quốc tế.",
                Amenities = "Wi-Fi tốc độ cao, Smart TV 55 inch, Máy pha cà phê, Bồn tắm đá cẩm thạch, Két sắt điện tử, Điều hòa hai chiều",
                ImageUrl = "/assets/img/room-deluxe-king.jpg",
                IsFeatured = true
            };
            var rtExec = new RoomType
            {
                Code = "RT-EXE",
                Name = "Executive Twin City View",
                Category = "Executive",
                BasePrice = 4450000,
                WeekendPrice = 4950000,
                AreaSqm = 48,
                MaxAdults = 3,
                MaxChildren = 1,
                BedType = "2 giường đôi cao cấp",
                ViewType = "Hướng Đại lộ Lê Nin & TP. Vinh",
                ShortDescription = "Không gian rộng rãi dành cho doanh nhân hoặc gia đình, đi kèm quyền lợi Executive Lounge.",
                Description = "Thiết kế tối ưu cho chuyến công tác và nghỉ dưỡng cao cấp với hai giường đôi êm ái, bàn làm việc lớn và tầm nhìn bao quát ánh đèn thành phố Vinh về đêm.",
                Amenities = "Wi-Fi tốc độ cao, Quyền lợi Executive Lounge, Bồn tắm nằm, Smart TV 55 inch, Bàn làm việc tiêu chuẩn, Minibar tinh tuyển",
                ImageUrl = "/assets/img/room-executive-twin.jpg",
                IsFeatured = true
            };
            var rtJunior = new RoomType
            {
                Code = "RT-JNR",
                Name = "Công Chúa Junior Suite",
                Category = "Suite",
                BasePrice = 6900000,
                WeekendPrice = 7600000,
                AreaSqm = 75,
                MaxAdults = 3,
                MaxChildren = 2,
                BedType = "1 giường King + Phòng khách riêng",
                ViewType = "Ban công toàn cảnh sông Lam",
                ShortDescription = "Phòng khách tách biệt, ban công riêng hướng sông Lam và dịch vụ trà chiều miễn phí mỗi ngày.",
                Description = "Trải nghiệm không gian nghỉ dưỡng thượng lưu với phòng khách tách biệt bằng hệ lam gỗ sồi, ban công đón nắng sớm bên dòng sông Lam và dịch vụ chuẩn bị phòng buổi tối.",
                Amenities = "Phòng khách riêng, Ban công sông Lam, Trà chiều miễn phí, Bồn tắm đá tự nhiên, Máy pha Espresso, Quản gia hỗ trợ",
                ImageUrl = "/assets/img/room-junior-suite.jpg",
                IsFeatured = true
            };
            var rtPres = new RoomType
            {
                Code = "RT-PRS",
                Name = "Presidential Suite",
                Category = "Suite",
                BasePrice = 16500000,
                WeekendPrice = 18500000,
                AreaSqm = 180,
                MaxAdults = 4,
                MaxChildren = 2,
                BedType = "2 phòng ngủ Master + Đại sảnh tiếp khách",
                ViewType = "Toàn cảnh 270° Sông Lam & Thành phố",
                ShortDescription = "Đỉnh cao xa hoa với phòng ăn riêng, quản gia 24/7 và dịch vụ xe sang đưa đón sân bay Vinh.",
                Description = "Không gian lưu trú biểu tượng dành cho nguyên thủ và khách VIP với trần cao hai tầng, phòng khách đại sảnh, phòng ăn riêng biệt, bồn tắm Jacuzzi và quản gia phục vụ 24/7.",
                Amenities = "Quản gia riêng 24/7, Đưa đón sân bay Vinh bằng xe sang, Phòng ăn & bếp riêng, Jacuzzi toàn cảnh, Champagne chào mừng, Spa tại phòng",
                ImageUrl = "/assets/img/room-presidential-suite.jpg",
                IsFeatured = true
            };
            db.RoomTypes.AddRange(rtDeluxe, rtExec, rtJunior, rtPres);
            db.SaveChanges();

            // 5. Physical Rooms (16 rooms)
            var rooms = new[]
            {
                new Room { RoomNumber = "A-101", BuildingId = bA.BuildingId, FloorId = fA1.FloorId, RoomTypeId = rtDeluxe.RoomTypeId, Status = "Available", HousekeepingStaff = "Phạm Thị Thu Hà" },
                new Room { RoomNumber = "A-102", BuildingId = bA.BuildingId, FloorId = fA1.FloorId, RoomTypeId = rtDeluxe.RoomTypeId, Status = "Occupied", HousekeepingStaff = "Nguyễn Thị Mai" },
                new Room { RoomNumber = "A-103", BuildingId = bA.BuildingId, FloorId = fA1.FloorId, RoomTypeId = rtDeluxe.RoomTypeId, Status = "Dirty", HousekeepingStaff = "Lê Thị Lan", Notes = "Khách vừa trả phòng 11:30" },
                new Room { RoomNumber = "A-104", BuildingId = bA.BuildingId, FloorId = fA1.FloorId, RoomTypeId = rtDeluxe.RoomTypeId, Status = "Available", HousekeepingStaff = "Phạm Thị Thu Hà" },
                new Room { RoomNumber = "A-201", BuildingId = bA.BuildingId, FloorId = fA2.FloorId, RoomTypeId = rtDeluxe.RoomTypeId, Status = "Reserved", HousekeepingStaff = "Phạm Thị Thu Hà" },
                new Room { RoomNumber = "A-202", BuildingId = bA.BuildingId, FloorId = fA2.FloorId, RoomTypeId = rtDeluxe.RoomTypeId, Status = "Available", HousekeepingStaff = "Nguyễn Thị Mai" },
                new Room { RoomNumber = "C-101", BuildingId = bC.BuildingId, FloorId = fC1.FloorId, RoomTypeId = rtExec.RoomTypeId, Status = "Available", HousekeepingStaff = "Lê Thị Lan" },
                new Room { RoomNumber = "C-102", BuildingId = bC.BuildingId, FloorId = fC1.FloorId, RoomTypeId = rtExec.RoomTypeId, Status = "Occupied", HousekeepingStaff = "Nguyễn Thị Mai" },
                new Room { RoomNumber = "C-103", BuildingId = bC.BuildingId, FloorId = fC1.FloorId, RoomTypeId = rtExec.RoomTypeId, Status = "Available", HousekeepingStaff = "Lê Thị Lan" },
                new Room { RoomNumber = "C-104", BuildingId = bC.BuildingId, FloorId = fC1.FloorId, RoomTypeId = rtExec.RoomTypeId, Status = "Cleaning", HousekeepingStaff = "Phạm Thị Thu Hà" },
                new Room { RoomNumber = "B-201", BuildingId = bB.BuildingId, FloorId = fB2.FloorId, RoomTypeId = rtJunior.RoomTypeId, Status = "Available", HousekeepingStaff = "Phạm Thị Thu Hà" },
                new Room { RoomNumber = "B-202", BuildingId = bB.BuildingId, FloorId = fB2.FloorId, RoomTypeId = rtJunior.RoomTypeId, Status = "Occupied", HousekeepingStaff = "Nguyễn Thị Mai" },
                new Room { RoomNumber = "B-203", BuildingId = bB.BuildingId, FloorId = fB2.FloorId, RoomTypeId = rtJunior.RoomTypeId, Status = "Maintenance", HousekeepingStaff = "Đặng Quốc Tuấn", Notes = "Bảo trì cảm biến điều hòa âm trần" },
                new Room { RoomNumber = "B-301", BuildingId = bB.BuildingId, FloorId = fB3.FloorId, RoomTypeId = rtJunior.RoomTypeId, Status = "Available", HousekeepingStaff = "Lê Thị Lan" },
                new Room { RoomNumber = "D-VIP01", BuildingId = bD.BuildingId, FloorId = fD1.FloorId, RoomTypeId = rtPres.RoomTypeId, Status = "Available", HousekeepingStaff = "Phạm Thị Thu Hà" },
                new Room { RoomNumber = "D-VIP02", BuildingId = bD.BuildingId, FloorId = fD1.FloorId, RoomTypeId = rtPres.RoomTypeId, Status = "Reserved", HousekeepingStaff = "Phạm Thị Thu Hà" }
            };
            db.Rooms.AddRange(rooms);
            db.SaveChanges();

            // 6. Services (100% synced with Cong-Chua/test)
            db.Services.AddRange(
                new Service { Code = "SV-DIN-01", Name = "L'Orangerie All-Day Dining", Category = "Dining", Price = 1250000, Unit = "Khách", OpeningHours = "06:00 - 22:30", Location = "Tầng 1 — Tòa A", Description = "Nhà hàng ẩm thực Á – Âu đương đại và buffet sáng chuẩn 5 sao trong không gian ngập tràn ánh sáng tự nhiên.", ImageUrl = "/assets/img/dining-lorangerie.jpg" },
                new Service { Code = "SV-DIN-02", Name = "Imperial Cantonese Kitchen", Category = "Dining", Price = 1650000, Unit = "Khách", OpeningHours = "11:00 - 22:00", Location = "Tầng 2 — Tòa A", Description = "Tinh hoa ẩm thực Quảng Đông và hải sản Cửa Lò cao cấp với hệ thống phòng ăn VIP riêng tư.", ImageUrl = "/assets/img/dining-cantonese.jpg" },
                new Service { Code = "SV-DIN-03", Name = "Lam River Sky Lounge", Category = "Dining", Price = 550000, Unit = "Cocktail / Trà chiều", OpeningHours = "15:00 - 00:00", Location = "Tầng 18 — Tòa B", Description = "Sky bar tầng thượng tầm nhìn toàn cảnh sông Lam lung linh về đêm cùng bộ sưu tập rượu vang thượng hạng.", ImageUrl = "/assets/img/dining-sky-lounge.jpg" },
                new Service { Code = "SV-SPA-01", Name = "Công Chúa Spa & Trị liệu Thảo mộc", Category = "Spa", Price = 1450000, Unit = "90 phút", OpeningHours = "09:00 - 22:00", Location = "Tầng 3 — Tòa A", Description = "Liệu trình massage đá nóng, tinh dầu thảo mộc tự nhiên và xông hơi khô/ướt phục hồi năng lượng.", ImageUrl = "/assets/img/facility-spa.jpg" },
                new Service { Code = "SV-WEL-01", Name = "Hồ bơi vô cực tầng thượng", Category = "Wellness", Price = 0, Unit = "Miễn phí khách lưu trú", OpeningHours = "06:00 - 21:00", Location = "Tầng Thượng — Tòa A", Description = "Hồ bơi tràn viền nước ấm quanh năm hướng thẳng ra dòng sông Lam thơ mộng.", ImageUrl = "/assets/img/facility-infinity-pool.jpg" },
                new Service { Code = "SV-WEL-02", Name = "Phòng Gym 24/7 & Yoga", Category = "Wellness", Price = 0, Unit = "Miễn phí khách lưu trú", OpeningHours = "Mở cửa 24/7", Location = "Tầng 4 — Tòa A", Description = "Trang bị máy tập Technogym hiện đại bậc nhất, tầm nhìn panorama cùng huấn luyện viên cá nhân theo yêu cầu.", ImageUrl = "/assets/img/facility-gym.jpg" },
                new Service { Code = "SV-EVT-01", Name = "Grand Ballroom Công Chúa", Category = "Events", Price = 45000000, Unit = "Sự kiện / Nửa ngày", OpeningHours = "07:00 - 23:00", Location = "Tầng 2 — Tòa C", Description = "Đại sảnh không cột sức chứa 600 khách, màn hình LED 4K chuyên nghiệp cho hội nghị và tiệc cưới đẳng cấp.", ImageUrl = "/assets/img/facility-ballroom.jpg" }
            );

            // 7. Departments & Employees
            var dFo = new Department { Code = "FO", Name = "Tiền sảnh & Lễ tân", HeadName = "Trần Ngọc Bảo Trân", MonthlyBudget = 320000000, Description = "Đón tiếp, nhận trả phòng, Concierge 24/7" };
            var dHk = new Department { Code = "HK", Name = "Buồng phòng & Giặt là", HeadName = "Phạm Thị Thu Hà", MonthlyBudget = 280000000, Description = "Vệ sinh phòng nghỉ, kiểm định chất lượng 5 sao" };
            var dFb = new Department { Code = "FB", Name = "Ẩm thực & Nhà hàng (F&B)", HeadName = "Vũ Minh Châu", MonthlyBudget = 450000000, Description = "L'Orangerie, Imperial Cantonese, Sky Lounge & Tiệc" };
            var dEng = new Department { Code = "ENG", Name = "Kỹ thuật & Bảo trì", HeadName = "Đặng Quốc Tuấn", MonthlyBudget = 190000000, Description = "HVAC, điện nước, bảo trì tòa nhà" };
            var dFin = new Department { Code = "FIN", Name = "Tài chính & Kế toán", HeadName = "Bùi Thị Tuyết", MonthlyBudget = 165000000, Description = "Kế toán tổng hợp, thu ngân, đối soát" };
            var dHr = new Department { Code = "HR", Name = "Hành chính & Nhân sự", HeadName = "Nguyễn Văn Quản Lý", MonthlyBudget = 210000000, Description = "Tuyển dụng, đào tạo chuẩn 5 sao & an ninh" };
            db.Departments.AddRange(dFo, dHk, dFb, dEng, dFin, dHr);
            db.SaveChanges();

            db.Employees.AddRange(
                new Employee { EmployeeCode = "NV-001", FullName = "Nguyễn Văn Quản Lý", DepartmentId = dHr.DepartmentId, Position = "Tổng Quản Lý (GM)", Email = "gm@congchuahotel.vn", Phone = "0901 000 001", Address = "Phường Hưng Phúc, TP. Vinh", BaseSalary = 55000000, HireDate = new DateTime(2022, 1, 15) },
                new Employee { EmployeeCode = "NV-002", FullName = "Trần Ngọc Bảo Trân", DepartmentId = dFo.DepartmentId, Position = "Trưởng bộ phận Lễ tân", Email = "reception@congchuahotel.vn", Phone = "0902 111 222", Address = "Phường Lê Mao, TP. Vinh", BaseSalary = 26000000, HireDate = new DateTime(2022, 6, 10) },
                new Employee { EmployeeCode = "NV-003", FullName = "Phạm Thị Thu Hà", DepartmentId = dHk.DepartmentId, Position = "Giám sát trưởng Buồng phòng", Email = "housekeeping@congchuahotel.vn", Phone = "0903 222 333", Address = "Phường Hà Huy Tập, TP. Vinh", BaseSalary = 21000000, HireDate = new DateTime(2023, 2, 1) },
                new Employee { EmployeeCode = "NV-004", FullName = "Vũ Minh Châu", DepartmentId = dFb.DepartmentId, Position = "Giám đốc Ẩm thực (F&B)", Email = "restaurant@congchuahotel.vn", Phone = "0905 444 555", Address = "Phường Trường Thi, TP. Vinh", BaseSalary = 34000000, HireDate = new DateTime(2022, 8, 20) },
                new Employee { EmployeeCode = "NV-005", FullName = "Đặng Quốc Tuấn", DepartmentId = dEng.DepartmentId, Position = "Kỹ sư trưởng", Email = "engineering@congchuahotel.vn", Phone = "0904 333 444", Address = "Phường Bến Thủy, TP. Vinh", BaseSalary = 29000000, HireDate = new DateTime(2022, 9, 5) },
                new Employee { EmployeeCode = "NV-006", FullName = "Bùi Thị Tuyết", DepartmentId = dFin.DepartmentId, Position = "Kế toán trưởng", Email = "accountant@congchuahotel.vn", Phone = "0906 555 666", Address = "Phường Hưng Bình, TP. Vinh", BaseSalary = 31000000, HireDate = new DateTime(2023, 1, 12) }
            );

            // 8. Suppliers & Inventory
            var sup1 = new Supplier { Code = "NCC-01", Name = "Công ty Amenities Khách sạn 5★ Việt", Category = "Đồ dùng buồng phòng", ContactPerson = "Lê Minh Hoàng", Phone = "0988 123 456", Email = "sales@amenitiesviet.vn", Address = "TP. Vinh, Nghệ An" };
            var sup2 = new Supplier { Code = "NCC-02", Name = "Hải sản Tươi sống Cửa Lò Premium", Category = "Thực phẩm & Bếp", ContactPerson = "Nguyễn Thanh Hải", Phone = "0977 234 567", Email = "order@haisancualo.vn", Address = "Thị xã Cửa Lò, Nghệ An" };
            var sup3 = new Supplier { Code = "NCC-03", Name = "Vang & Đồ uống Nhập khẩu Đông Dương", Category = "Đồ uống & Bar", ContactPerson = "Trần Hoàng Anh", Phone = "0966 345 678", Email = "vip@wineindochine.vn", Address = "Hà Nội" };
            db.Suppliers.AddRange(sup1, sup2, sup3);
            db.SaveChanges();

            db.Inventories.AddRange(
                new Inventory { Sku = "AMN-001", Name = "Bộ Amenities hữu cơ cao cấp Công Chúa", Category = "Buồng phòng", Unit = "Bộ", QuantityInStock = 420, MinStockLevel = 100, UnitCost = 42000, SupplierId = sup1.SupplierId },
                new Inventory { Sku = "LIN-002", Name = "Khăn tắm Cotton Ai Cập 600gsm", Category = "Buồng phòng", Unit = "Chiếc", QuantityInStock = 180, MinStockLevel = 60, UnitCost = 185000, SupplierId = sup1.SupplierId },
                new Inventory { Sku = "FB-003", Name = "Tôm hùm biển Cửa Lò loại 1", Category = "Bếp chính", Unit = "Kg", QuantityInStock = 18, MinStockLevel = 25, UnitCost = 1150000, SupplierId = sup2.SupplierId },
                new Inventory { Sku = "BAR-004", Name = "Champagne Moët & Chandon Impérial", Category = "Sky Lounge", Unit = "Chai", QuantityInStock = 32, MinStockLevel = 15, UnitCost = 1450000, SupplierId = sup3.SupplierId },
                new Inventory { Sku = "SPA-005", Name = "Tinh dầu sả chanh & trầm hương nguyên chất", Category = "Công Chúa Spa", Unit = "Lọ 100ml", QuantityInStock = 12, MinStockLevel = 20, UnitCost = 320000, SupplierId = sup1.SupplierId }
            );

            // 9. Guests & Sample Bookings + Invoices + Payments
            var g1 = new Guest { UserId = uCustomer.UserId, FullName = "Nguyễn Minh Anh", Email = "khachhang@congchuahotel.vn", Phone = "0912 345 678", IdNumber = "040196001234", Nationality = "Việt Nam", Address = "TP. Hà Nội", LoyaltyTier = "Platinum", LoyaltyPoints = 18500, Preferences = "Tầng cao hướng sông Lam, thêm gối lông vũ" };
            var g2 = new Guest { FullName = "Phạm Nhật Minh Quân", Email = "minhquan@luxury.vn", Phone = "0909 112 233", IdNumber = "079095001122", Nationality = "Việt Nam", Address = "TP. Hồ Chí Minh", LoyaltyTier = "Gold", LoyaltyPoints = 9400, Preferences = "Bữa sáng sớm 06:30, phòng yên tĩnh" };
            var g3 = new Guest { FullName = "Alexander Wright", Email = "a.wright@londonmail.co.uk", Phone = "+44 7700 900077", IdNumber = "UK8892011", Nationality = "Anh Quốc", Address = "London, UK", LoyaltyTier = "Gold", LoyaltyPoints = 7200, Preferences = "Đưa đón sân bay Vinh" };
            var g4 = new Guest { FullName = "Lê Hoàng Bảo Ngọc", Email = "baongoc@gmail.com", Phone = "0918 668 899", IdNumber = "040198005566", Nationality = "Việt Nam", Address = "Đà Nẵng", LoyaltyTier = "Silver", LoyaltyPoints = 4100, Preferences = "Hoa tươi chào mừng" };
            db.Guests.AddRange(g1, g2, g3, g4);
            db.SaveChanges();

            var bk1 = new Booking
            {
                BookingCode = "CC-20261201-1001",
                GuestId = g1.GuestId,
                CheckInDate = DateTime.Today.AddDays(-1),
                CheckOutDate = DateTime.Today.AddDays(2),
                Adults = 2, Children = 0,
                SubTotal = 11550000, TaxAmount = 1155000, TotalAmount = 12705000, DepositAmount = 5000000,
                Status = "CheckedIn", Source = "Website Trực tiếp", PaymentMethod = "Chuyển khoản QR",
                SpecialRequests = "Nhận phòng tầng cao nhìn thẳng ra sông Lam"
            };
            var bk2 = new Booking
            {
                BookingCode = "CC-20261201-1002",
                GuestId = g2.GuestId,
                CheckInDate = DateTime.Today,
                CheckOutDate = DateTime.Today.AddDays(3),
                Adults = 2, Children = 1,
                SubTotal = 20700000, TaxAmount = 2070000, TotalAmount = 22770000, DepositAmount = 22770000,
                Status = "CheckedIn", Source = "Khách đoàn doanh nghiệp", PaymentMethod = "Thẻ tín dụng",
                SpecialRequests = "Đặt thêm 1 suất Spa buổi chiều"
            };
            var bk3 = new Booking
            {
                BookingCode = "CC-20261202-1003",
                GuestId = g3.GuestId,
                CheckInDate = DateTime.Today.AddDays(2),
                CheckOutDate = DateTime.Today.AddDays(5),
                Adults = 2, Children = 0,
                SubTotal = 13350000, TaxAmount = 1335000, TotalAmount = 14685000, DepositAmount = 4000000,
                Status = "Confirmed", Source = "Website Trực tiếp", PaymentMethod = "Thanh toán tại khách sạn",
                SpecialRequests = "Đón sân bay Vinh chuyến 14:30"
            };
            var bk4 = new Booking
            {
                BookingCode = "CC-20261202-1004",
                GuestId = g4.GuestId,
                CheckInDate = DateTime.Today.AddDays(4),
                CheckOutDate = DateTime.Today.AddDays(6),
                Adults = 2, Children = 0,
                SubTotal = 7700000, TaxAmount = 770000, TotalAmount = 8470000, DepositAmount = 0,
                Status = "Pending", Source = "Website Trực tiếp", PaymentMethod = "Thanh toán tại khách sạn",
                SpecialRequests = "Kỷ niệm ngày cưới, nhờ trang trí hoa tươi"
            };
            db.Bookings.AddRange(bk1, bk2, bk3, bk4);
            db.SaveChanges();

            db.BookingRooms.AddRange(
                new BookingRoom { BookingId = bk1.BookingId, RoomTypeId = rtDeluxe.RoomTypeId, RoomId = rooms[1].RoomId, Quantity = 1, Nights = 3, UnitPrice = 3850000, LineTotal = 11550000 },
                new BookingRoom { BookingId = bk2.BookingId, RoomTypeId = rtJunior.RoomTypeId, RoomId = rooms[11].RoomId, Quantity = 1, Nights = 3, UnitPrice = 6900000, LineTotal = 20700000 },
                new BookingRoom { BookingId = bk3.BookingId, RoomTypeId = rtExec.RoomTypeId, RoomId = rooms[7].RoomId, Quantity = 1, Nights = 3, UnitPrice = 4450000, LineTotal = 13350000 },
                new BookingRoom { BookingId = bk4.BookingId, RoomTypeId = rtDeluxe.RoomTypeId, Quantity = 1, Nights = 2, UnitPrice = 3850000, LineTotal = 7700000 }
            );

            var inv1 = new Invoice { InvoiceCode = "HD-202612-1001", BookingId = bk1.BookingId, RoomCharges = 11550000, ServiceCharges = 1450000, TaxAmount = 1300000, TotalAmount = 14300000, PaidAmount = 5000000, Status = "Partial" };
            var inv2 = new Invoice { InvoiceCode = "HD-202612-1002", BookingId = bk2.BookingId, RoomCharges = 20700000, ServiceCharges = 2500000, TaxAmount = 2320000, TotalAmount = 25520000, PaidAmount = 25520000, Status = "Paid" };
            var inv3 = new Invoice { InvoiceCode = "HD-202612-1003", BookingId = bk3.BookingId, RoomCharges = 13350000, ServiceCharges = 0, TaxAmount = 1335000, TotalAmount = 14685000, PaidAmount = 4000000, Status = "Partial" };
            db.Invoices.AddRange(inv1, inv2, inv3);
            db.SaveChanges();

            db.Payments.AddRange(
                new Payment { InvoiceId = inv1.InvoiceId, Amount = 5000000, PaymentMethod = "Chuyển khoản QR", TransactionRef = "QR-VCB-9901", Notes = "Đặt cọc giữ phòng" },
                new Payment { InvoiceId = inv2.InvoiceId, Amount = 25520000, PaymentMethod = "Thẻ tín dụng Visa", TransactionRef = "POS-VISA-8812", Notes = "Thanh toán toàn bộ hóa đơn" },
                new Payment { InvoiceId = inv3.InvoiceId, Amount = 4000000, PaymentMethod = "Chuyển khoản QR", TransactionRef = "QR-TCB-7745", Notes = "Cọc xác nhận phòng" }
            );

            // 10. Reviews, News, Offers, Housekeeping, Maintenance, RestaurantOrders, Settings
            db.Reviews.AddRange(
                new Review { GuestName = "Trần Minh Quân", Location = "Hà Nội", Rating = 5, RoomStayed = "Deluxe King River View", Comment = "Phòng nhìn thẳng ra sông Lam tuyệt đẹp, nội thất gỗ sồi sang trọng và nhân viên lễ tân đón tiếp vô cùng tinh tế.", CreatedAt = DateTime.Today.AddDays(-12) },
                new Review { GuestName = "Nguyễn Thảo Vy", Location = "TP. Hồ Chí Minh", Rating = 5, RoomStayed = "Công Chúa Junior Suite", Comment = "Bữa sáng tại L'Orangerie rất phong phú, hồ bơi vô cực ngắm hoàng hôn và Công Chúa Spa thật sự thư giãn.", CreatedAt = DateTime.Today.AddDays(-8) },
                new Review { GuestName = "Lê Hoàng Nam", Location = "Đà Nẵng", Rating = 5, RoomStayed = "Executive Twin City View", Comment = "Không gian hội nghị Grand Ballroom chuyên nghiệp, âm thanh chuẩn và đội ngũ hỗ trợ phản hồi cực kỳ nhanh chóng.", CreatedAt = DateTime.Today.AddDays(-5) },
                new Review { GuestName = "David Miller", Location = "Singapore", Rating = 5, RoomStayed = "Presidential Suite", Comment = "An unforgettable 5-star sanctuary by the Lam River. Exceptional butler service and exquisite Cantonese dining.", CreatedAt = DateTime.Today.AddDays(-2) }
            );

            db.NewsPosts.AddRange(
                new NewsPost { Title = "Khám phá vẻ đẹp bình minh trên dòng sông Lam từ ban công Công Chúa", Category = "Điểm đến", Summary = "Trải nghiệm khoảnh khắc sương mai tan dần trên mặt nước sông Lam và hành trình văn hóa đặc sắc xứ Nghệ.", Content = "Từ ban công các hạng phòng hướng sông tại Khách sạn Công Chúa, du khách có thể thu trọn vẻ đẹp thơ mộng của dòng sông Lam hiền hòa vào lúc bình minh. Chỉ cách bãi biển Cửa Lò 20 phút di chuyển và liền kề các di tích văn hóa lịch sử xứ Nghệ, Công Chúa là điểm dừng chân lý tưởng cho mọi hành trình khám phá miền Trung.", ImageUrl = "/assets/img/blog-lam-river.jpg", PublishedAt = DateTime.Today.AddDays(-10) },
                new NewsPost { Title = "Thực đơn mùa đông thượng hạng tại nhà hàng L'Orangerie", Category = "Ẩm thực", Summary = "Bếp trưởng ra mắt thực đơn 6 món kết hợp hải sản Cửa Lò cùng kỹ thuật ẩm thực Pháp đương đại.", Content = "Mùa đông năm nay, nhà hàng L'Orangerie All-Day Dining giới thiệu bộ thực đơn tinh tuyển kết hợp tôm hùm biển Cửa Lò, thăn bò Wagyu nướng đá và vang đỏ Bordeaux tuyển chọn trong không gian ngập tràn ánh nến ấm cúng.", ImageUrl = "/assets/img/dining-cantonese.jpg", PublishedAt = DateTime.Today.AddDays(-6) },
                new NewsPost { Title = "Xu hướng tiệc cưới tối giản sang trọng tại Grand Ballroom", Category = "Sự kiện", Summary = "Không gian sảnh tiệc không cột với ánh sáng vàng champagne và hoa tươi nghệ thuật cho ngày trọng đại.", Content = "Grand Ballroom Khách sạn Công Chúa mang đến giải pháp tổ chức tiệc cưới và hội nghị chuẩn 5 sao với sức chứa lên tới 600 khách, màn hình LED 4K sắc nét và đội ngũ chuyên gia sự kiện đồng hành trọn gói.", ImageUrl = "/assets/img/facility-ballroom.jpg", PublishedAt = DateTime.Today.AddDays(-3) }
            );

            db.Offers.AddRange(
                new Offer { Title = "Kỳ Nghỉ Cuối Tuần Trọn Vẹn", PromoCode = "CC-WEEKEND", Badge = "Giảm 20%", PriceFrom = 3850000, Summary = "Nghỉ dưỡng 2 đêm cuối tuần tặng kèm bữa sáng L'Orangerie, trà chiều Sông Lam và trả phòng muộn đến 15:00.", Details = "Áp dụng cho các đặt phòng từ Thứ 6 đến Chủ Nhật. Bao gồm bữa sáng buffet cho 2 khách, 1 set trà chiều tại Lam River Sky Lounge, miễn phí hồ bơi vô cực & Gym 24/7, cùng ưu đãi giảm 15% tại Công Chúa Spa.", ImageUrl = "/assets/img/offer-weekend.jpg", ValidUntil = DateTime.Today.AddMonths(3) },
                new Offer { Title = "Đêm Tiệc Á – Âu & Thư Giãn Spa", PromoCode = "CC-ROMANCE", Badge = "Gói Cặp Đôi", PriceFrom = 5200000, Summary = "Trải nghiệm bữa tối 4 món dưới ánh nến tại Sky Lounge kết hợp 60 phút trị liệu đá nóng tại Công Chúa Spa.", Details = "Gói nghỉ dưỡng lãng mạn bao gồm 1 đêm phòng Deluxe King River View, trang trí hoa hồng & rượu vang chào mừng, bữa tối Fine Dining cho 2 người và liệu trình thư giãn toàn thân tại Công Chúa Spa.", ImageUrl = "/assets/img/dining-sky-lounge.jpg", ValidUntil = DateTime.Today.AddMonths(2) },
                new Offer { Title = "Ưu đãi Hội nghị & Sự kiện Doanh nghiệp", PromoCode = "CC-MICE", Badge = "Doanh nghiệp", PriceFrom = 1250000, Summary = "Gói hội nghị trọn gói tại Grand Ballroom kèm tiệc trà sáng/chiều và ưu đãi giá phòng cho khách đoàn.", Details = "Dành cho đoàn từ 30 khách trở lên: miễn phí màn hình LED 4K, hệ thống âm thanh hội thảo chuẩn quốc tế, 2 tiệc trà tea-break cao cấp và ưu đãi 25% giá phòng lưu trú cho đại biểu.", ImageUrl = "/assets/img/facility-ballroom.jpg", ValidUntil = DateTime.Today.AddMonths(6) }
            );

            db.HousekeepingTasks.AddRange(
                new HousekeepingTask { RoomId = rooms[2].RoomId, AssignedStaff = "Lê Thị Lan", TaskType = "Dọn trả phòng", Priority = "Khẩn cấp", Status = "Chờ dọn", Notes = "Khách mới nhận phòng lúc 14:00" },
                new HousekeepingTask { RoomId = rooms[9].RoomId, AssignedStaff = "Phạm Thị Thu Hà", TaskType = "Tổng vệ sinh 5★", Priority = "Cao", Status = "Đang dọn", Notes = "Thay toàn bộ ga trải giường và bổ sung minibar" }
            );

            db.MaintenanceRequests.AddRange(
                new MaintenanceRequest { RoomId = rooms[12].RoomId, Title = "Thay cảm biến nhiệt độ điều hòa âm trần phòng B-203", Description = "Điều hòa làm lạnh không đều khi chỉnh dưới 22°C", Priority = "Khẩn cấp", Status = "Đang xử lý", AssignedTo = "Đặng Quốc Tuấn" },
                new MaintenanceRequest { RoomId = rooms[0].RoomId, Title = "Kiểm tra khóa từ cửa ban công A-101", Description = "Bảo dưỡng định kỳ trước khi đón khách VIP", Priority = "Thấp", Status = "Hoàn thành", AssignedTo = "Đặng Quốc Tuấn", CompletedAt = DateTime.Now.AddHours(-3) }
            );

            db.RestaurantOrders.AddRange(
                new RestaurantOrder { VenueName = "L'Orangerie All-Day Dining", GuestName = "Nguyễn Minh Anh", Phone = "0912 345 678", TableOrRoom = "Bàn T-02", ReservationTime = DateTime.Today.AddHours(19), GuestsCount = 2, OrderItems = "Thăn bò Wagyu nướng đá ×1, Tôm hùm Cửa Lò sốt Truffle ×1", TotalAmount = 4250000, Status = "Đã xác nhận" },
                new RestaurantOrder { VenueName = "Lam River Sky Lounge", GuestName = "Phạm Nhật Minh Quân", Phone = "0909 112 233", TableOrRoom = "Bàn S-04", ReservationTime = DateTime.Today.AddHours(20).AddMinutes(30), GuestsCount = 4, OrderItems = "Set Trà chiều Sông Lam ×2, Champagne Moët ×1", TotalAmount = 4600000, Status = "Đang phục vụ" }
            );

            db.HotelSettings.AddRange(
                new HotelSetting { Key = "HotelName", Label = "Tên khách sạn", Value = "Khách sạn Công Chúa 5★" },
                new HotelSetting { Key = "Address", Label = "Địa chỉ", Value = "Đại lộ Lê Nin, TP. Vinh, Nghệ An" },
                new HotelSetting { Key = "Hotline", Label = "Hotline đặt phòng 24/7", Value = "+84 238 388 9999" },
                new HotelSetting { Key = "Email", Label = "Email liên hệ", Value = "reservations@congchuahotel.vn" },
                new HotelSetting { Key = "CheckInTime", Label = "Giờ nhận phòng tiêu chuẩn", Value = "14:00" },
                new HotelSetting { Key = "CheckOutTime", Label = "Giờ trả phòng tiêu chuẩn", Value = "12:00" },
                new HotelSetting { Key = "VatRate", Label = "Thuế VAT & Phí dịch vụ (%)", Value = "10" }
            );

            db.SaveChanges();
        }

        private static void EnsureChatTablesExist(CongChuaHotelContext db)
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
