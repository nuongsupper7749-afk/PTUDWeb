(function (window) {
    'use strict';

    const STORE_KEY = 'congchua_hms_db_v1';
    const SESSION_KEY = 'congchua_hms_session_v1';
    const FLASH_KEY = 'congchua_hms_flash_v1';

    function dateOffset(days, hours, minutes) {
        const d = new Date();
        d.setHours(hours || 0, minutes || 0, 0, 0);
        d.setDate(d.getDate() + (days || 0));
        return d.toISOString();
    }

    function createSeedData() {
        return {
            roles: [
                { RoleId: 1, Name: 'Admin', Description: 'Quản trị tối cao toàn hệ thống Công Chúa HMS' },
                { RoleId: 2, Name: 'Manager', Description: 'Ban Giám đốc & Trưởng bộ phận vận hành' },
                { RoleId: 3, Name: 'Staff', Description: 'Nhân viên Lễ tân, Buồng phòng, Nhà hàng, Kỹ thuật' },
                { RoleId: 4, Name: 'Customer', Description: 'Khách hàng hội viên website Công Chúa' }
            ],
            permissions: [
                { PermissionId: 1, Code: 'ROOMS_MANAGE', Name: 'Quản lý phòng & hạng phòng', Module: 'Lưu trú' },
                { PermissionId: 2, Code: 'BOOKINGS_MANAGE', Name: 'Xác nhận, Check-in, Check-out đơn đặt', Module: 'Lưu trú' },
                { PermissionId: 3, Code: 'FINANCE_MANAGE', Name: 'Hóa đơn, thanh toán & doanh thu', Module: 'Tài chính' },
                { PermissionId: 4, Code: 'HR_MANAGE', Name: 'Quản trị nhân sự & bộ phận', Module: 'Nhân sự' },
                { PermissionId: 5, Code: 'INVENTORY_MANAGE', Name: 'Kho vật tư & nhà cung cấp', Module: 'Kho' },
                { PermissionId: 6, Code: 'SYSTEM_ADMIN', Name: 'Quản trị tài khoản, RBAC & cài đặt', Module: 'Hệ thống' }
            ],
            rolePermissions: [
                { RoleId: 1, PermissionId: 1 }, { RoleId: 1, PermissionId: 2 }, { RoleId: 1, PermissionId: 3 },
                { RoleId: 1, PermissionId: 4 }, { RoleId: 1, PermissionId: 5 }, { RoleId: 1, PermissionId: 6 },
                { RoleId: 2, PermissionId: 1 }, { RoleId: 2, PermissionId: 2 }, { RoleId: 2, PermissionId: 3 },
                { RoleId: 2, PermissionId: 4 }, { RoleId: 2, PermissionId: 5 },
                { RoleId: 3, PermissionId: 2 }
            ],
            users: [
                { UserId: 1, Username: 'admin', Email: 'admin@congchuahotel.vn', Password: 'CC-Admin#2026!', FullName: 'Quản trị viên Công Chúa', Phone: '0238 388 9999', IsActive: true, CreatedAt: '2026-12-02T02:59:43.000Z', LastLoginAt: '2026-12-02T02:59:44.000Z', RoleIds: [1] },
                { UserId: 2, Username: 'manager', Email: 'manager@congchuahotel.vn', Password: 'CC-Manager#2026!', FullName: 'Nguyễn Văn Quản Lý (Manager)', Phone: '0901 000 001', IsActive: true, CreatedAt: '2026-12-02T02:59:43.000Z', LastLoginAt: null, RoleIds: [2] },
                { UserId: 3, Username: 'reception', Email: 'reception@congchuahotel.vn', Password: 'CC-Staff#2026!', FullName: 'Trần Ngọc Bảo Trân (Lễ tân)', Phone: '0902 111 222', IsActive: true, CreatedAt: '2026-12-02T02:59:43.000Z', LastLoginAt: null, RoleIds: [3] },
                { UserId: 4, Username: 'khachhang', Email: 'khachhang@congchuahotel.vn', Password: '123456', FullName: 'Nguyễn Minh Anh', Phone: '0912 345 678', IsActive: true, CreatedAt: '2026-12-02T02:59:43.000Z', LastLoginAt: null, RoleIds: [4] }
            ],
            buildings: [
                { BuildingId: 1, Code: 'BLD-A', Name: 'Tòa A — Lam River Wing', TotalFloors: 5, ManagerName: 'Nguyễn Văn Quản Lý', Status: 'Đang vận hành', Description: "Khu phòng hướng sông Lam và nhà hàng L'Orangerie" },
                { BuildingId: 2, Code: 'BLD-B', Name: 'Tòa B — Công Chúa Suite Tower', TotalFloors: 8, ManagerName: 'Trần Ngọc Bảo Trân', Status: 'Đang vận hành', Description: 'Khu hạng Suite cao cấp và Lam River Sky Lounge' },
                { BuildingId: 3, Code: 'BLD-C', Name: 'Tòa C — Executive & Ballroom', TotalFloors: 6, ManagerName: 'Lê Hoàng Khang', Status: 'Đang vận hành', Description: 'Khu phòng Executive và Đại sảnh Grand Ballroom' },
                { BuildingId: 4, Code: 'BLD-D', Name: 'Khu D — Presidential Suites', TotalFloors: 2, ManagerName: 'Phạm Nhật Minh', Status: 'Đang vận hành', Description: 'Phòng Tổng thống riêng biệt với quản gia 24/7' }
            ],
            floors: [
                { FloorId: 1, BuildingId: 1, FloorNumber: 1, Name: 'Tầng 1 — Tòa A' },
                { FloorId: 2, BuildingId: 1, FloorNumber: 2, Name: 'Tầng 2 — Tòa A' },
                { FloorId: 3, BuildingId: 2, FloorNumber: 2, Name: 'Tầng 2 — Tòa B' },
                { FloorId: 4, BuildingId: 2, FloorNumber: 3, Name: 'Tầng 3 — Tòa B' },
                { FloorId: 5, BuildingId: 3, FloorNumber: 1, Name: 'Tầng 1 — Tòa C' },
                { FloorId: 6, BuildingId: 4, FloorNumber: 1, Name: 'Tầng 1 — Khu D' }
            ],
            roomTypes: [
                {
                    RoomTypeId: 1, Code: 'RT-DLX', Name: 'Deluxe King River View', Category: 'Deluxe',
                    BasePrice: 3850000, WeekendPrice: 4250000, AreaSqm: 42, MaxAdults: 2, MaxChildren: 1,
                    BedType: '1 giường King (2m × 2m)', ViewType: 'Hướng sông Lam',
                    ShortDescription: 'Tầm nhìn toàn cảnh dòng sông Lam thơ mộng, nội thất gỗ sồi tự nhiên và đá cẩm thạch màu be.',
                    Description: 'Sở hữu tầm nhìn toàn cảnh dòng sông Lam thơ mộng, phòng Deluxe King kết hợp hài hòa giữa nội thất gỗ sồi tự nhiên, đá cẩm thạch màu be và hệ thống cửa kính cách âm chuẩn quốc tế.',
                    Amenities: 'Wi-Fi tốc độ cao, Smart TV 55 inch, Máy pha cà phê, Bồn tắm đá cẩm thạch, Két sắt điện tử, Điều hòa hai chiều',
                    ImageUrl: '../test/img/room-deluxe-king.jpg', IsFeatured: true, IsActive: true
                },
                {
                    RoomTypeId: 2, Code: 'RT-EXE', Name: 'Executive Twin City View', Category: 'Executive',
                    BasePrice: 4450000, WeekendPrice: 4950000, AreaSqm: 48, MaxAdults: 3, MaxChildren: 1,
                    BedType: '2 giường đôi cao cấp', ViewType: 'Hướng Đại lộ Lê Nin & TP. Vinh',
                    ShortDescription: 'Không gian rộng rãi dành cho doanh nhân hoặc gia đình, đi kèm quyền lợi Executive Lounge.',
                    Description: 'Thiết kế tối ưu cho chuyến công tác và nghỉ dưỡng cao cấp với hai giường đôi êm ái, bàn làm việc lớn và tầm nhìn bao quát ánh đèn thành phố Vinh về đêm.',
                    Amenities: 'Wi-Fi tốc độ cao, Quyền lợi Executive Lounge, Bồn tắm nằm, Smart TV 55 inch, Bàn làm việc tiêu chuẩn, Minibar tinh tuyển',
                    ImageUrl: '../test/img/room-executive-twin.jpg', IsFeatured: true, IsActive: true
                },
                {
                    RoomTypeId: 3, Code: 'RT-JNR', Name: 'Công Chúa Junior Suite', Category: 'Suite',
                    BasePrice: 6900000, WeekendPrice: 7600000, AreaSqm: 75, MaxAdults: 3, MaxChildren: 2,
                    BedType: '1 giường King + Phòng khách riêng', ViewType: 'Ban công toàn cảnh sông Lam',
                    ShortDescription: 'Phòng khách tách biệt, ban công riêng hướng sông Lam và dịch vụ trà chiều miễn phí mỗi ngày.',
                    Description: 'Trải nghiệm không gian nghỉ dưỡng thượng lưu với phòng khách tách biệt bằng hệ lam gỗ sồi, ban công đón nắng sớm bên dòng sông Lam và dịch vụ chuẩn bị phòng buổi tối.',
                    Amenities: 'Phòng khách riêng, Ban công sông Lam, Trà chiều miễn phí, Bồn tắm đá tự nhiên, Máy pha Espresso, Quản gia hỗ trợ',
                    ImageUrl: '../test/img/room-junior-suite.jpg', IsFeatured: true, IsActive: true
                },
                {
                    RoomTypeId: 4, Code: 'RT-PRS', Name: 'Presidential Suite', Category: 'Suite',
                    BasePrice: 16500000, WeekendPrice: 18500000, AreaSqm: 180, MaxAdults: 4, MaxChildren: 2,
                    BedType: '2 phòng ngủ Master + Đại sảnh tiếp khách', ViewType: 'Toàn cảnh 270° Sông Lam & Thành phố',
                    ShortDescription: 'Đỉnh cao xa hoa với phòng ăn riêng, quản gia 24/7 và dịch vụ xe sang đưa đón sân bay Vinh.',
                    Description: 'Không gian lưu trú biểu tượng dành cho nguyên thủ và khách VIP với trần cao hai tầng, phòng khách đại sảnh, phòng ăn riêng biệt, bồn tắm Jacuzzi và quản gia phục vụ 24/7.',
                    Amenities: 'Quản gia riêng 24/7, Đưa đón sân bay Vinh bằng xe sang, Phòng ăn & bếp riêng, Jacuzzi toàn cảnh, Champagne chào mừng, Spa tại phòng',
                    ImageUrl: '../test/img/room-presidential-suite.jpg', IsFeatured: true, IsActive: true
                }
            ],
            rooms: [
                { RoomId: 1, RoomNumber: 'A-101', BuildingId: 1, FloorId: 1, RoomTypeId: 1, Status: 'Available', HousekeepingStaff: 'Phạm Thị Thu Hà', Notes: '', IsActive: true },
                { RoomId: 2, RoomNumber: 'A-102', BuildingId: 1, FloorId: 1, RoomTypeId: 1, Status: 'Occupied', HousekeepingStaff: 'Nguyễn Thị Mai', Notes: '', IsActive: true },
                { RoomId: 3, RoomNumber: 'A-103', BuildingId: 1, FloorId: 1, RoomTypeId: 1, Status: 'Dirty', HousekeepingStaff: 'Lê Thị Lan', Notes: 'Khách vừa trả phòng 11:30', IsActive: true },
                { RoomId: 4, RoomNumber: 'A-104', BuildingId: 1, FloorId: 1, RoomTypeId: 1, Status: 'Available', HousekeepingStaff: 'Phạm Thị Thu Hà', Notes: '', IsActive: true },
                { RoomId: 5, RoomNumber: 'A-201', BuildingId: 1, FloorId: 2, RoomTypeId: 1, Status: 'Reserved', HousekeepingStaff: 'Phạm Thị Thu Hà', Notes: '', IsActive: true },
                { RoomId: 6, RoomNumber: 'A-202', BuildingId: 1, FloorId: 2, RoomTypeId: 1, Status: 'Available', HousekeepingStaff: 'Nguyễn Thị Mai', Notes: '', IsActive: true },
                { RoomId: 7, RoomNumber: 'C-101', BuildingId: 3, FloorId: 5, RoomTypeId: 2, Status: 'Available', HousekeepingStaff: 'Lê Thị Lan', Notes: '', IsActive: true },
                { RoomId: 8, RoomNumber: 'C-102', BuildingId: 3, FloorId: 5, RoomTypeId: 2, Status: 'Occupied', HousekeepingStaff: 'Nguyễn Thị Mai', Notes: '', IsActive: true },
                { RoomId: 9, RoomNumber: 'C-103', BuildingId: 3, FloorId: 5, RoomTypeId: 2, Status: 'Available', HousekeepingStaff: 'Lê Thị Lan', Notes: '', IsActive: true },
                { RoomId: 10, RoomNumber: 'C-104', BuildingId: 3, FloorId: 5, RoomTypeId: 2, Status: 'Cleaning', HousekeepingStaff: 'Phạm Thị Thu Hà', Notes: '', IsActive: true },
                { RoomId: 11, RoomNumber: 'B-201', BuildingId: 2, FloorId: 3, RoomTypeId: 3, Status: 'Available', HousekeepingStaff: 'Phạm Thị Thu Hà', Notes: '', IsActive: true },
                { RoomId: 12, RoomNumber: 'B-202', BuildingId: 2, FloorId: 3, RoomTypeId: 3, Status: 'Occupied', HousekeepingStaff: 'Nguyễn Thị Mai', Notes: '', IsActive: true },
                { RoomId: 13, RoomNumber: 'B-203', BuildingId: 2, FloorId: 3, RoomTypeId: 3, Status: 'Maintenance', HousekeepingStaff: 'Đặng Quốc Tuấn', Notes: 'Bảo trì cảm biến điều hòa âm trần', IsActive: true },
                { RoomId: 14, RoomNumber: 'B-301', BuildingId: 2, FloorId: 4, RoomTypeId: 3, Status: 'Available', HousekeepingStaff: 'Lê Thị Lan', Notes: '', IsActive: true },
                { RoomId: 15, RoomNumber: 'D-VIP01', BuildingId: 4, FloorId: 6, RoomTypeId: 4, Status: 'Available', HousekeepingStaff: 'Phạm Thị Thu Hà', Notes: '', IsActive: true },
                { RoomId: 16, RoomNumber: 'D-VIP02', BuildingId: 4, FloorId: 6, RoomTypeId: 4, Status: 'Reserved', HousekeepingStaff: 'Phạm Thị Thu Hà', Notes: '', IsActive: true }
            ],
            services: [
                { ServiceId: 1, Code: 'SV-DIN-01', Name: "L'Orangerie All-Day Dining", Category: 'Dining', Price: 1250000, Unit: 'Khách', OpeningHours: '06:00 - 22:30', Location: 'Tầng 1 — Tòa A', Description: 'Nhà hàng ẩm thực Á – Âu đương đại và buffet sáng chuẩn 5 sao trong không gian ngập tràn ánh sáng tự nhiên.', ImageUrl: '../test/img/dining-lorangerie.jpg', IsActive: true },
                { ServiceId: 2, Code: 'SV-DIN-02', Name: 'Imperial Cantonese Kitchen', Category: 'Dining', Price: 1650000, Unit: 'Khách', OpeningHours: '11:00 - 22:00', Location: 'Tầng 2 — Tòa A', Description: 'Tinh hoa ẩm thực Quảng Đông và hải sản Cửa Lò cao cấp với hệ thống phòng ăn VIP riêng tư.', ImageUrl: '../test/img/dining-cantonese.jpg', IsActive: true },
                { ServiceId: 3, Code: 'SV-DIN-03', Name: 'Lam River Sky Lounge', Category: 'Dining', Price: 550000, Unit: 'Cocktail / Trà chiều', OpeningHours: '15:00 - 00:00', Location: 'Tầng 18 — Tòa B', Description: 'Sky bar tầng thượng tầm nhìn toàn cảnh sông Lam lung linh về đêm cùng bộ sưu tập rượu vang thượng hạng.', ImageUrl: '../test/img/dining-sky-lounge.jpg', IsActive: true },
                { ServiceId: 4, Code: 'SV-SPA-01', Name: 'Công Chúa Spa & Trị liệu Thảo mộc', Category: 'Spa', Price: 1450000, Unit: '90 phút', OpeningHours: '09:00 - 22:00', Location: 'Tầng 3 — Tòa A', Description: 'Liệu trình massage đá nóng, tinh dầu thảo mộc tự nhiên và xông hơi khô/ướt phục hồi năng lượng.', ImageUrl: '../test/img/facility-spa.jpg', IsActive: true },
                { ServiceId: 5, Code: 'SV-WEL-01', Name: 'Hồ bơi vô cực tầng thượng', Category: 'Wellness', Price: 0, Unit: 'Miễn phí khách lưu trú', OpeningHours: '06:00 - 21:00', Location: 'Tầng Thượng — Tòa A', Description: 'Hồ bơi tràn viền nước ấm quanh năm hướng thẳng ra dòng sông Lam thơ mộng.', ImageUrl: '../test/img/facility-infinity-pool.jpg', IsActive: true },
                { ServiceId: 6, Code: 'SV-WEL-02', Name: 'Phòng Gym 24/7 & Yoga', Category: 'Wellness', Price: 0, Unit: 'Miễn phí khách lưu trú', OpeningHours: 'Mở cửa 24/7', Location: 'Tầng 4 — Tòa A', Description: 'Trang bị máy tập Technogym hiện đại bậc nhất, tầm nhìn panorama cùng huấn luyện viên cá nhân theo yêu cầu.', ImageUrl: '../test/img/facility-gym.jpg', IsActive: true },
                { ServiceId: 7, Code: 'SV-EVT-01', Name: 'Grand Ballroom Công Chúa', Category: 'Events', Price: 45000000, Unit: 'Sự kiện / Nửa ngày', OpeningHours: '07:00 - 23:00', Location: 'Tầng 2 — Tòa C', Description: 'Đại sảnh không cột sức chứa 600 khách, màn hình LED 4K chuyên nghiệp cho hội nghị và tiệc cưới đẳng cấp.', ImageUrl: '../test/img/facility-ballroom.jpg', IsActive: true }
            ],
            departments: [
                { DepartmentId: 1, Code: 'FO', Name: 'Tiền sảnh & Lễ tân', HeadName: 'Trần Ngọc Bảo Trân', MonthlyBudget: 320000000, Description: 'Đón tiếp, nhận trả phòng, Concierge 24/7' },
                { DepartmentId: 2, Code: 'HK', Name: 'Buồng phòng & Giặt là', HeadName: 'Phạm Thị Thu Hà', MonthlyBudget: 280000000, Description: 'Vệ sinh phòng nghỉ, kiểm định chất lượng 5 sao' },
                { DepartmentId: 3, Code: 'FB', Name: 'Ẩm thực & Nhà hàng (F&B)', HeadName: 'Vũ Minh Châu', MonthlyBudget: 450000000, Description: "L'Orangerie, Imperial Cantonese, Sky Lounge & Tiệc" },
                { DepartmentId: 4, Code: 'ENG', Name: 'Kỹ thuật & Bảo trì', HeadName: 'Đặng Quốc Tuấn', MonthlyBudget: 190000000, Description: 'HVAC, điện nước, bảo trì tòa nhà' },
                { DepartmentId: 5, Code: 'FIN', Name: 'Tài chính & Kế toán', HeadName: 'Bùi Thị Tuyết', MonthlyBudget: 165000000, Description: 'Kế toán tổng hợp, thu ngân, đối soát' },
                { DepartmentId: 6, Code: 'HR', Name: 'Hành chính & Nhân sự', HeadName: 'Nguyễn Văn Quản Lý', MonthlyBudget: 210000000, Description: 'Tuyển dụng, đào tạo chuẩn 5 sao & an ninh' }
            ],
            employees: [
                { EmployeeId: 1, EmployeeCode: 'NV-001', FullName: 'Nguyễn Văn Quản Lý', DepartmentId: 6, Position: 'Tổng Quản Lý (GM)', Email: 'gm@congchuahotel.vn', Phone: '0901 000 001', Address: 'Phường Hưng Phúc, TP. Vinh', Shift: 'Ca Sáng (07:00 - 15:00)', BaseSalary: 55000000, HireDate: '2022-01-15', Status: 'Đang làm việc' },
                { EmployeeId: 2, EmployeeCode: 'NV-002', FullName: 'Trần Ngọc Bảo Trân', DepartmentId: 1, Position: 'Trưởng bộ phận Lễ tân', Email: 'reception@congchuahotel.vn', Phone: '0902 111 222', Address: 'Phường Lê Mao, TP. Vinh', Shift: 'Ca Sáng (07:00 - 15:00)', BaseSalary: 26000000, HireDate: '2022-06-10', Status: 'Đang làm việc' },
                { EmployeeId: 3, EmployeeCode: 'NV-003', FullName: 'Phạm Thị Thu Hà', DepartmentId: 2, Position: 'Giám sát trưởng Buồng phòng', Email: 'housekeeping@congchuahotel.vn', Phone: '0903 222 333', Address: 'Phường Hà Huy Tập, TP. Vinh', Shift: 'Ca Sáng (07:00 - 15:00)', BaseSalary: 21000000, HireDate: '2023-02-01', Status: 'Đang làm việc' },
                { EmployeeId: 4, EmployeeCode: 'NV-004', FullName: 'Vũ Minh Châu', DepartmentId: 3, Position: 'Giám đốc Ẩm thực (F&B)', Email: 'restaurant@congchuahotel.vn', Phone: '0905 444 555', Address: 'Phường Trường Thi, TP. Vinh', Shift: 'Ca Sáng (07:00 - 15:00)', BaseSalary: 34000000, HireDate: '2022-08-20', Status: 'Đang làm việc' },
                { EmployeeId: 5, EmployeeCode: 'NV-005', FullName: 'Đặng Quốc Tuấn', DepartmentId: 4, Position: 'Kỹ sư trưởng', Email: 'engineering@congchuahotel.vn', Phone: '0904 333 444', Address: 'Phường Bến Thủy, TP. Vinh', Shift: 'Ca Sáng (07:00 - 15:00)', BaseSalary: 29000000, HireDate: '2022-09-05', Status: 'Đang làm việc' },
                { EmployeeId: 6, EmployeeCode: 'NV-006', FullName: 'Bùi Thị Tuyết', DepartmentId: 5, Position: 'Kế toán trưởng', Email: 'accountant@congchuahotel.vn', Phone: '0906 555 666', Address: 'Phường Hưng Bình, TP. Vinh', Shift: 'Ca Sáng (07:00 - 15:00)', BaseSalary: 31000000, HireDate: '2023-01-12', Status: 'Đang làm việc' }
            ],
            suppliers: [
                { SupplierId: 1, Code: 'NCC-01', Name: 'Công ty Amenities Khách sạn 5★ Việt', Category: 'Đồ dùng buồng phòng', ContactPerson: 'Lê Minh Hoàng', Phone: '0988 123 456', Email: 'sales@amenitiesviet.vn', Address: 'TP. Vinh, Nghệ An', IsActive: true },
                { SupplierId: 2, Code: 'NCC-02', Name: 'Hải sản Tươi sống Cửa Lò Premium', Category: 'Thực phẩm & Bếp', ContactPerson: 'Nguyễn Thanh Hải', Phone: '0977 234 567', Email: 'order@haisancualo.vn', Address: 'Thị xã Cửa Lò, Nghệ An', IsActive: true },
                { SupplierId: 3, Code: 'NCC-03', Name: 'Vang & Đồ uống Nhập khẩu Đông Dương', Category: 'Đồ uống & Bar', ContactPerson: 'Trần Hoàng Anh', Phone: '0966 345 678', Email: 'vip@wineindochine.vn', Address: 'Hà Nội', IsActive: true }
            ],
            inventories: [
                { InventoryId: 1, Sku: 'AMN-001', Name: 'Bộ Amenities hữu cơ cao cấp Công Chúa', Category: 'Buồng phòng', Unit: 'Bộ', QuantityInStock: 420, MinStockLevel: 100, UnitCost: 42000, SupplierId: 1, LastUpdated: dateOffset(0, 9, 0) },
                { InventoryId: 2, Sku: 'LIN-002', Name: 'Khăn tắm Cotton Ai Cập 600gsm', Category: 'Buồng phòng', Unit: 'Chiếc', QuantityInStock: 180, MinStockLevel: 60, UnitCost: 185000, SupplierId: 1, LastUpdated: dateOffset(0, 9, 0) },
                { InventoryId: 3, Sku: 'FB-003', Name: 'Tôm hùm biển Cửa Lò loại 1', Category: 'Bếp chính', Unit: 'Kg', QuantityInStock: 18, MinStockLevel: 25, UnitCost: 1150000, SupplierId: 2, LastUpdated: dateOffset(0, 9, 0) },
                { InventoryId: 4, Sku: 'BAR-004', Name: 'Champagne Moët & Chandon Impérial', Category: 'Sky Lounge', Unit: 'Chai', QuantityInStock: 32, MinStockLevel: 15, UnitCost: 1450000, SupplierId: 3, LastUpdated: dateOffset(0, 9, 0) },
                { InventoryId: 5, Sku: 'SPA-005', Name: 'Tinh dầu sả chanh & trầm hương nguyên chất', Category: 'Công Chúa Spa', Unit: 'Lọ 100ml', QuantityInStock: 12, MinStockLevel: 20, UnitCost: 320000, SupplierId: 1, LastUpdated: dateOffset(0, 9, 0) }
            ],
            guests: [
                { GuestId: 1, UserId: 4, FullName: 'Nguyễn Minh Anh', Email: 'khachhang@congchuahotel.vn', Phone: '0912 345 678', IdNumber: '040196001234', Nationality: 'Việt Nam', Address: 'TP. Hà Nội', LoyaltyTier: 'Platinum', LoyaltyPoints: 18500, Preferences: 'Tầng cao hướng sông Lam, thêm gối lông vũ', CreatedAt: dateOffset(-10, 8, 0) },
                { GuestId: 2, UserId: null, FullName: 'Phạm Nhật Minh Quân', Email: 'minhquan@luxury.vn', Phone: '0909 112 233', IdNumber: '079095001122', Nationality: 'Việt Nam', Address: 'TP. Hồ Chí Minh', LoyaltyTier: 'Gold', LoyaltyPoints: 9400, Preferences: 'Bữa sáng sớm 06:30, phòng yên tĩnh', CreatedAt: dateOffset(-8, 10, 0) },
                { GuestId: 3, UserId: null, FullName: 'Alexander Wright', Email: 'a.wright@londonmail.co.uk', Phone: '+44 7700 900077', IdNumber: 'UK8892011', Nationality: 'Anh Quốc', Address: 'London, UK', LoyaltyTier: 'Gold', LoyaltyPoints: 7200, Preferences: 'Đưa đón sân bay Vinh', CreatedAt: dateOffset(-5, 11, 0) },
                { GuestId: 4, UserId: null, FullName: 'Lê Hoàng Bảo Ngọc', Email: 'baongoc@gmail.com', Phone: '0918 668 899', IdNumber: '040198005566', Nationality: 'Việt Nam', Address: 'Đà Nẵng', LoyaltyTier: 'Silver', LoyaltyPoints: 4100, Preferences: 'Hoa tươi chào mừng', CreatedAt: dateOffset(-3, 14, 0) }
            ],
            bookings: [
                { BookingId: 1, BookingCode: 'CC-20261201-1001', GuestId: 1, CheckInDate: dateOffset(-1), CheckOutDate: dateOffset(2), Adults: 2, Children: 0, SubTotal: 11550000, TaxAmount: 1155000, DiscountAmount: 0, TotalAmount: 12705000, DepositAmount: 5000000, Status: 'CheckedIn', Source: 'Website Trực tiếp', PaymentMethod: 'Chuyển khoản QR', SpecialRequests: 'Nhận phòng tầng cao nhìn thẳng ra sông Lam', CreatedAt: dateOffset(-1, 9, 15) },
                { BookingId: 2, BookingCode: 'CC-20261201-1002', GuestId: 2, CheckInDate: dateOffset(0), CheckOutDate: dateOffset(3), Adults: 2, Children: 1, SubTotal: 20700000, TaxAmount: 2070000, DiscountAmount: 0, TotalAmount: 22770000, DepositAmount: 22770000, Status: 'CheckedIn', Source: 'Khách đoàn doanh nghiệp', PaymentMethod: 'Thẻ tín dụng', SpecialRequests: 'Đặt thêm 1 suất Spa buổi chiều', CreatedAt: dateOffset(-1, 14, 30) },
                { BookingId: 3, BookingCode: 'CC-20261202-1003', GuestId: 3, CheckInDate: dateOffset(2), CheckOutDate: dateOffset(5), Adults: 2, Children: 0, SubTotal: 13350000, TaxAmount: 1335000, DiscountAmount: 0, TotalAmount: 14685000, DepositAmount: 4000000, Status: 'Confirmed', Source: 'Website Trực tiếp', PaymentMethod: 'Thanh toán tại khách sạn', SpecialRequests: 'Đón sân bay Vinh chuyến 14:30', CreatedAt: dateOffset(0, 8, 20) },
                { BookingId: 4, BookingCode: 'CC-20261202-1004', GuestId: 4, CheckInDate: dateOffset(4), CheckOutDate: dateOffset(6), Adults: 2, Children: 0, SubTotal: 7700000, TaxAmount: 770000, DiscountAmount: 0, TotalAmount: 8470000, DepositAmount: 0, Status: 'Pending', Source: 'Website Trực tiếp', PaymentMethod: 'Thanh toán tại khách sạn', SpecialRequests: 'Kỷ niệm ngày cưới, nhờ trang trí hoa tươi', CreatedAt: dateOffset(0, 10, 45) }
            ],
            bookingRooms: [
                { BookingRoomId: 1, BookingId: 1, RoomTypeId: 1, RoomId: 2, Quantity: 1, Nights: 3, UnitPrice: 3850000, LineTotal: 11550000 },
                { BookingRoomId: 2, BookingId: 2, RoomTypeId: 3, RoomId: 12, Quantity: 1, Nights: 3, UnitPrice: 6900000, LineTotal: 20700000 },
                { BookingRoomId: 3, BookingId: 3, RoomTypeId: 2, RoomId: 8, Quantity: 1, Nights: 3, UnitPrice: 4450000, LineTotal: 13350000 },
                { BookingRoomId: 4, BookingId: 4, RoomTypeId: 1, RoomId: null, Quantity: 1, Nights: 2, UnitPrice: 3850000, LineTotal: 7700000 }
            ],
            invoices: [
                { InvoiceId: 1, InvoiceCode: 'HD-202612-1001', BookingId: 1, RoomCharges: 11550000, ServiceCharges: 1450000, TaxAmount: 1300000, DiscountAmount: 0, TotalAmount: 14300000, PaidAmount: 5000000, Status: 'Partial', IssuedAt: dateOffset(-1, 10, 0), Notes: '' },
                { InvoiceId: 2, InvoiceCode: 'HD-202612-1002', BookingId: 2, RoomCharges: 20700000, ServiceCharges: 2500000, TaxAmount: 2320000, DiscountAmount: 0, TotalAmount: 25520000, PaidAmount: 25520000, Status: 'Paid', IssuedAt: dateOffset(0, 9, 0), Notes: '' },
                { InvoiceId: 3, InvoiceCode: 'HD-202612-1003', BookingId: 3, RoomCharges: 13350000, ServiceCharges: 0, TaxAmount: 1335000, DiscountAmount: 0, TotalAmount: 14685000, PaidAmount: 4000000, Status: 'Partial', IssuedAt: dateOffset(0, 11, 0), Notes: '' }
            ],
            payments: [
                { PaymentId: 1, InvoiceId: 1, Amount: 5000000, PaymentMethod: 'Chuyển khoản QR', TransactionRef: 'QR-VCB-9901', Status: 'Completed', PaidAt: dateOffset(-1, 10, 15), Notes: 'Đặt cọc giữ phòng' },
                { PaymentId: 2, InvoiceId: 2, Amount: 25520000, PaymentMethod: 'Thẻ tín dụng Visa', TransactionRef: 'POS-VISA-8812', Status: 'Completed', PaidAt: dateOffset(0, 9, 10), Notes: 'Thanh toán toàn bộ hóa đơn' },
                { PaymentId: 3, InvoiceId: 3, Amount: 4000000, PaymentMethod: 'Chuyển khoản QR', TransactionRef: 'QR-TCB-7745', Status: 'Completed', PaidAt: dateOffset(0, 11, 20), Notes: 'Cọc xác nhận phòng' }
            ],
            housekeepingTasks: [
                { HousekeepingTaskId: 1, RoomId: 3, AssignedStaff: 'Lê Thị Lan', TaskType: 'Dọn trả phòng', Priority: 'Khẩn cấp', Status: 'Chờ dọn', Notes: 'Khách mới nhận phòng lúc 14:00', ScheduledDate: dateOffset(0, 8, 0), CompletedAt: null },
                { HousekeepingTaskId: 2, RoomId: 10, AssignedStaff: 'Phạm Thị Thu Hà', TaskType: 'Tổng vệ sinh 5★', Priority: 'Cao', Status: 'Đang dọn', Notes: 'Thay toàn bộ ga trải giường và bổ sung minibar', ScheduledDate: dateOffset(0, 9, 30), CompletedAt: null }
            ],
            maintenanceRequests: [
                { MaintenanceRequestId: 1, RoomId: 13, Title: 'Thay cảm biến nhiệt độ điều hòa âm trần phòng B-203', Description: 'Điều hòa làm lạnh không đều khi chỉnh dưới 22°C', Priority: 'Khẩn cấp', Status: 'Đang xử lý', AssignedTo: 'Đặng Quốc Tuấn', CreatedAt: dateOffset(0, 8, 30), CompletedAt: null },
                { MaintenanceRequestId: 2, RoomId: 1, Title: 'Kiểm tra khóa từ cửa ban công A-101', Description: 'Bảo dưỡng định kỳ trước khi đón khách VIP', Priority: 'Thấp', Status: 'Hoàn thành', AssignedTo: 'Đặng Quốc Tuấn', CreatedAt: dateOffset(-1, 15, 0), CompletedAt: dateOffset(0, 7, 0) }
            ],
            restaurantOrders: [
                { RestaurantOrderId: 1, VenueName: "L'Orangerie All-Day Dining", GuestName: 'Nguyễn Minh Anh', Phone: '0912 345 678', TableOrRoom: 'Bàn T-02', ReservationTime: dateOffset(0, 19, 0), GuestsCount: 2, OrderItems: 'Thăn bò Wagyu nướng đá ×1, Tôm hùm Cửa Lò sốt Truffle ×1', TotalAmount: 4250000, Status: 'Đã xác nhận', CreatedAt: dateOffset(0, 9, 0) },
                { RestaurantOrderId: 2, VenueName: 'Lam River Sky Lounge', GuestName: 'Phạm Nhật Minh Quân', Phone: '0909 112 233', TableOrRoom: 'Bàn S-04', ReservationTime: dateOffset(0, 20, 30), GuestsCount: 4, OrderItems: 'Set Trà chiều Sông Lam ×2, Champagne Moët ×1', TotalAmount: 4600000, Status: 'Đang phục vụ', CreatedAt: dateOffset(0, 10, 0) }
            ],
            hotelSettings: [
                { HotelSettingId: 1, Key: 'HotelName', Label: 'Tên khách sạn', Value: 'Khách sạn Công Chúa 5★' },
                { HotelSettingId: 2, Key: 'Address', Label: 'Địa chỉ', Value: 'Đại lộ Lê Nin, TP. Vinh, Nghệ An' },
                { HotelSettingId: 3, Key: 'Hotline', Label: 'Hotline đặt phòng 24/7', Value: '+84 238 388 9999' },
                { HotelSettingId: 4, Key: 'Email', Label: 'Email liên hệ', Value: 'reservations@congchuahotel.vn' },
                { HotelSettingId: 5, Key: 'CheckInTime', Label: 'Giờ nhận phòng tiêu chuẩn', Value: '14:00' },
                { HotelSettingId: 6, Key: 'CheckOutTime', Label: 'Giờ trả phòng tiêu chuẩn', Value: '12:00' },
                { HotelSettingId: 7, Key: 'VatRate', Label: 'Thuế VAT & Phí dịch vụ (%)', Value: '10' }
            ],
            contactMessages: []
        };
    }

    function getDb() {
        try {
            const raw = localStorage.getItem(STORE_KEY);
            if (raw) {
                const parsed = JSON.parse(raw);
                if (parsed && Array.isArray(parsed.rooms) && Array.isArray(parsed.roomTypes)) {
                    return parsed;
                }
            }
        } catch (_) {}
        const seed = createSeedData();
        saveDb(seed);
        return seed;
    }

    function saveDb(db) {
        try {
            localStorage.setItem(STORE_KEY, JSON.stringify(db));
        } catch (_) {}
    }

    function nextId(list, key) {
        return list.reduce((m, x) => Math.max(m, Number(x[key]) || 0), 0) + 1;
    }

    function formatVnd(amount) {
        const n = Math.round(Number(amount) || 0);
        return n.toLocaleString('vi-VN') + ' ₫';
    }

    function formatDate(iso, withYear) {
        if (!iso) return '—';
        const d = new Date(iso);
        if (isNaN(d.getTime())) return String(iso);
        const dd = String(d.getDate()).padStart(2, '0');
        const mm = String(d.getMonth() + 1).padStart(2, '0');
        const yyyy = d.getFullYear();
        return withYear === false ? `${dd}/${mm}` : `${dd}/${mm}/${yyyy}`;
    }

    function formatDateTime(iso, withYear) {
        if (!iso) return '—';
        const d = new Date(iso);
        if (isNaN(d.getTime())) return String(iso);
        const dd = String(d.getDate()).padStart(2, '0');
        const mm = String(d.getMonth() + 1).padStart(2, '0');
        const yyyy = d.getFullYear();
        const hh = String(d.getHours()).padStart(2, '0');
        const mi = String(d.getMinutes()).padStart(2, '0');
        return withYear === false ? `${dd}/${mm} ${hh}:${mi}` : `${dd}/${mm}/${yyyy} ${hh}:${mi}`;
    }

    function resolveImageUrl(url) {
        if (!url) return '../test/img/room-deluxe-king.jpg';
        if (url.startsWith('/assets/img/')) return '../test/img/' + url.slice('/assets/img/'.length);
        return url;
    }

    function bookingStatusMeta(status) {
        switch (status) {
            case 'Pending': return { label: 'Chờ xác nhận', css: 'badge-warning' };
            case 'Confirmed': return { label: 'Đã xác nhận', css: 'badge-info' };
            case 'CheckedIn': return { label: 'Đang lưu trú', css: 'badge-success' };
            case 'CheckedOut': return { label: 'Đã trả phòng', css: 'badge-secondary' };
            case 'Cancelled': return { label: 'Đã hủy', css: 'badge-danger' };
            default: return { label: status || '—', css: 'badge-secondary' };
        }
    }

    function roomStatusMeta(status) {
        switch (status) {
            case 'Available': return { label: 'Trống sẵn sàng', css: 'badge-success' };
            case 'Occupied': return { label: 'Đang có khách', css: 'badge-primary' };
            case 'Reserved': return { label: 'Đã đặt trước', css: 'badge-info' };
            case 'Dirty': return { label: 'Chờ dọn phòng', css: 'badge-warning' };
            case 'Cleaning': return { label: 'Đang dọn dẹp', css: 'badge-warning' };
            case 'Maintenance': return { label: 'Đang bảo trì', css: 'badge-danger' };
            default: return { label: status || '—', css: 'badge-secondary' };
        }
    }

    function escapeHtml(str) {
        return String(str == null ? '' : str)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    function setFlash(type, message) {
        try {
            sessionStorage.setItem(FLASH_KEY, JSON.stringify({ type, message }));
        } catch (_) {}
    }

    function popFlash() {
        try {
            const raw = sessionStorage.getItem(FLASH_KEY);
            if (!raw) return null;
            sessionStorage.removeItem(FLASH_KEY);
            return JSON.parse(raw);
        } catch (_) {
            return null;
        }
    }

    function getSession() {
        try {
            const raw = localStorage.getItem(SESSION_KEY);
            if (!raw) return null;
            return JSON.parse(raw);
        } catch (_) {
            return null;
        }
    }

    function login(usernameOrEmail, password) {
        const db = getDb();
        const key = String(usernameOrEmail || '').trim().toLowerCase();
        const user = db.users.find(u => u.IsActive && (u.Email.toLowerCase() === key || u.Username.toLowerCase() === key));
        if (!user || user.Password !== password) {
            return { ok: false, error: 'Tài khoản hoặc mật khẩu quản trị chưa chính xác.' };
        }
        const roleNames = (user.RoleIds || [])
            .map(id => db.roles.find(r => r.RoleId === id)?.Name)
            .filter(Boolean);
        if (!roleNames.some(r => r === 'Admin' || r === 'Manager' || r === 'Staff')) {
            return { ok: false, error: 'Tài khoản này không có quyền truy cập Cổng quản trị Công Chúa HMS.' };
        }
        user.LastLoginAt = new Date().toISOString();
        saveDb(db);
        const session = {
            userId: user.UserId,
            username: user.Username,
            email: user.Email,
            fullName: user.FullName,
            roles: roleNames
        };
        localStorage.setItem(SESSION_KEY, JSON.stringify(session));
        return { ok: true, session };
    }

    function logout() {
        localStorage.removeItem(SESSION_KEY);
        window.location.href = 'login.html';
    }

    function generateCode(prefix, withDay) {
        const d = new Date();
        const yyyy = d.getFullYear();
        const mm = String(d.getMonth() + 1).padStart(2, '0');
        const dd = String(d.getDate()).padStart(2, '0');
        const rnd = Math.floor(1000 + Math.random() * 9000);
        return withDay ? `${prefix}-${yyyy}${mm}${dd}-${rnd}` : `${prefix}-${yyyy}${mm}-${rnd}`;
    }

    function todayInputDate(addDays) {
        const d = new Date();
        d.setDate(d.getDate() + (addDays || 0));
        const yyyy = d.getFullYear();
        const mm = String(d.getMonth() + 1).padStart(2, '0');
        const dd = String(d.getDate()).padStart(2, '0');
        return `${yyyy}-${mm}-${dd}`;
    }

    window.CongChuaAdmin = {
        getDb,
        saveDb,
        nextId,
        formatVnd,
        formatDate,
        formatDateTime,
        resolveImageUrl,
        bookingStatusMeta,
        roomStatusMeta,
        escapeHtml,
        setFlash,
        popFlash,
        getSession,
        login,
        logout,
        generateCode,
        todayInputDate
    };
})(window);
