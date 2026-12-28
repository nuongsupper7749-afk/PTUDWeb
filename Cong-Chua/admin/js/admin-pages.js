(function (window, document) {
    'use strict';

    const A = window.CongChuaAdmin;
    const esc = A.escapeHtml;

    const PAGE_ROLES = {
        'home': ['Admin', 'Manager'],
        'revenue': ['Admin', 'Manager'],
        'front-office': ['Admin', 'Manager', 'Staff'],
        'reservations': ['Admin', 'Manager', 'Staff'],
        'reservation-details': ['Admin', 'Manager', 'Staff'],
        'rooms': ['Admin', 'Manager', 'Staff'],
        'room-create': ['Admin', 'Manager'],
        'room-edit': ['Admin', 'Manager'],
        'room-details': ['Admin', 'Manager', 'Staff'],
        'room-types': ['Admin', 'Manager'],
        'room-type-create': ['Admin', 'Manager'],
        'room-type-edit': ['Admin', 'Manager'],
        'buildings': ['Admin', 'Manager'],
        'housekeeping': ['Admin', 'Manager', 'Staff'],
        'guests': ['Admin', 'Manager', 'Staff'],
        'restaurant': ['Admin', 'Manager', 'Staff'],
        'services': ['Admin', 'Manager'],
        'invoices': ['Admin', 'Manager', 'Staff'],
        'invoice-details': ['Admin', 'Manager', 'Staff'],
        'accounting': ['Admin', 'Manager'],
        'inventory': ['Admin', 'Manager'],
        'suppliers': ['Admin', 'Manager'],
        'departments': ['Admin', 'Manager'],
        'employees': ['Admin', 'Manager'],
        'maintenance': ['Admin', 'Manager', 'Staff'],
        'users': ['Admin'],
        'roles': ['Admin'],
        'settings': ['Admin'],
        'access-denied': ['Admin', 'Manager', 'Staff']
    };

    const PAGE_CTRL = {
        'home': 'Home',
        'revenue': 'Revenue',
        'front-office': 'FrontOffice',
        'reservations': 'Reservations',
        'reservation-details': 'Reservations',
        'rooms': 'Rooms',
        'room-create': 'Rooms',
        'room-edit': 'Rooms',
        'room-details': 'Rooms',
        'room-types': 'RoomTypes',
        'room-type-create': 'RoomTypes',
        'room-type-edit': 'RoomTypes',
        'buildings': 'Buildings',
        'housekeeping': 'Housekeeping',
        'guests': 'Guests',
        'restaurant': 'Restaurant',
        'services': 'Services',
        'invoices': 'Invoices',
        'invoice-details': 'Invoices',
        'accounting': 'Accounting',
        'inventory': 'Inventory',
        'suppliers': 'Suppliers',
        'departments': 'Departments',
        'employees': 'Employees',
        'maintenance': 'Maintenance',
        'users': 'Users',
        'roles': 'Roles',
        'settings': 'Settings',
        'access-denied': 'Account'
    };

    function qs(key) {
        return new URLSearchParams(window.location.search).get(key);
    }

    function hasRole(session, role) {
        return !!(session && Array.isArray(session.roles) && session.roles.includes(role));
    }

    function checkAuth(page) {
        const session = A.getSession();
        if (!session) {
            const ret = encodeURIComponent(window.location.pathname.split('/').pop() + window.location.search);
            window.location.replace('login.html?returnUrl=' + ret);
            return null;
        }
        const allowed = PAGE_ROLES[page] || ['Admin', 'Manager', 'Staff'];
        const ok = allowed.some(r => hasRole(session, r));
        if (!ok && page !== 'access-denied') {
            const reqPath = encodeURIComponent('/Admin/' + (PAGE_CTRL[page] || page));
            window.location.replace('access-denied.html?path=' + reqPath);
            return null;
        }
        return session;
    }

    function renderShell(session, page, title, bodyHtml) {
        document.title = `${title} — Khách sạn Công Chúa HMS`;

        const ctrl = PAGE_CTRL[page] || 'Home';
        const active = name => (ctrl === name ? 'nav-item active' : 'nav-item');
        const fullName = session.fullName || session.username || 'Quản trị viên';
        const initials = fullName.trim() ? fullName.trim().charAt(0).toUpperCase() : 'CC';
        const isAdmin = hasRole(session, 'Admin');
        const isManager = isAdmin || hasRole(session, 'Manager');
        const roleTitle = isAdmin
            ? 'Quản trị hệ thống (Admin)'
            : hasRole(session, 'Manager')
                ? 'Ban Quản lý (Manager)'
                : 'Cổng Lễ tân & Vận hành';
        const homeHref = isManager ? 'index.html' : 'front-office.html';
        const breadcrumbGroup = isAdmin
            ? 'Công Chúa HMS — Admin'
            : isManager
                ? 'Công Chúa HMS — Manager'
                : 'Công Chúa HMS — Lễ tân';

        const flash = A.popFlash();
        let alertHtml = '';
        if (flash && flash.message) {
            if (flash.type === 'error') {
                alertHtml = `<div class="hms-alert hms-alert-err"><span><i class="fa-solid fa-circle-exclamation"></i> ${esc(flash.message)}</span><button type="button" onclick="this.parentElement.remove()" style="background:none;border:none;font-size:16px;cursor:pointer">&times;</button></div>`;
            } else {
                alertHtml = `<div class="hms-alert hms-alert-ok"><span><i class="fa-solid fa-circle-check"></i> ${esc(flash.message)}</span><button type="button" onclick="this.parentElement.remove()" style="background:none;border:none;font-size:16px;cursor:pointer">&times;</button></div>`;
            }
        }

        const sidebarHtml = `
        <aside class="sidebar" id="sidebar">
            <div class="sidebar-brand">
                <a href="${homeHref}" class="brand-left" style="text-decoration:none">
                    <div class="brand-logo"><img src="img/cong-chua-mark.svg" alt="Công Chúa HMS" /></div>
                    <div class="brand-text">
                        <h1>Công Chúa HMS</h1>
                        <span>${esc(roleTitle)}</span>
                    </div>
                </a>
                <button type="button" class="collapse-btn" onclick="document.getElementById('sidebar').classList.toggle('collapsed')" title="Thu gọn menu">
                    <i class="fa-solid fa-bars-staggered"></i>
                </button>
            </div>

            <div class="sidebar-scroll">
                ${isManager ? `
                <div class="nav-group">
                    <div class="nav-group-header"><span>1. Tổng quan</span></div>
                    <a href="index.html" class="${active('Home')}"><i class="fa-solid fa-table-columns nav-icon"></i><span class="nav-label">Bảng điều khiển</span></a>
                    <a href="revenue.html" class="${active('Revenue')}"><i class="fa-solid fa-chart-line nav-icon"></i><span class="nav-label">Báo cáo doanh thu</span></a>
                </div>` : ''}

                <div class="nav-group">
                    <div class="nav-group-header"><span>${isManager ? '2. Vận hành lưu trú' : '1. Nghiệp vụ Tiền sảnh & Phòng'}</span></div>
                    <a href="front-office.html" class="${active('FrontOffice')}"><i class="fa-solid fa-bell-concierge nav-icon"></i><span class="nav-label">Tiền sảnh &amp; Lễ tân</span></a>
                    <a href="reservations.html" class="${active('Reservations')}"><i class="fa-solid fa-calendar-check nav-icon"></i><span class="nav-label">Đặt phòng</span></a>
                    <a href="rooms.html" class="${active('Rooms')}"><i class="fa-solid fa-bed nav-icon"></i><span class="nav-label">${isManager ? 'Quản lý phòng' : 'Sơ đồ & Trạng thái phòng'}</span></a>
                    ${isManager ? `
                    <a href="room-types.html" class="${active('RoomTypes')}"><i class="fa-solid fa-layer-group nav-icon"></i><span class="nav-label">Hạng phòng &amp; Giá</span></a>
                    <a href="buildings.html" class="${active('Buildings')}"><i class="fa-solid fa-building nav-icon"></i><span class="nav-label">Tòa nhà &amp; Tầng</span></a>
                    ` : ''}
                    <a href="housekeeping.html" class="${active('Housekeeping')}"><i class="fa-solid fa-broom nav-icon"></i><span class="nav-label">Buồng phòng (HK)</span></a>
                </div>

                <div class="nav-group">
                    <div class="nav-group-header"><span>${isManager ? '3. Khách hàng & Dịch vụ' : '2. Khách hàng & Dịch vụ'}</span></div>
                    <a href="guests.html" class="${active('Guests')}"><i class="fa-solid fa-users nav-icon"></i><span class="nav-label">Hồ sơ khách hàng</span></a>
                    <a href="restaurant.html" class="${active('Restaurant')}"><i class="fa-solid fa-utensils nav-icon"></i><span class="nav-label">Nhà hàng &amp; Đặt bàn</span></a>
                    ${isManager ? `
                    <a href="services.html" class="${active('Services')}"><i class="fa-solid fa-spa nav-icon"></i><span class="nav-label">Dịch vụ 5 sao</span></a>
                    ` : ''}
                </div>

                <div class="nav-group">
                    <div class="nav-group-header"><span>${isManager ? '4. Tài chính & Kho' : '3. Thanh toán & Kỹ thuật'}</span></div>
                    <a href="invoices.html" class="${active('Invoices')}"><i class="fa-solid fa-file-invoice-dollar nav-icon"></i><span class="nav-label">Hóa đơn &amp; Thanh toán</span></a>
                    ${isManager ? `
                    <a href="accounting.html" class="${active('Accounting')}"><i class="fa-solid fa-scale-balanced nav-icon"></i><span class="nav-label">Kế toán &amp; Lương</span></a>
                    <a href="inventory.html" class="${active('Inventory')}"><i class="fa-solid fa-boxes-stacked nav-icon"></i><span class="nav-label">Kho vật tư</span></a>
                    <a href="suppliers.html" class="${active('Suppliers')}"><i class="fa-solid fa-truck-field nav-icon"></i><span class="nav-label">Nhà cung cấp</span></a>
                    ` : `
                    <a href="maintenance.html" class="${active('Maintenance')}"><i class="fa-solid fa-screwdriver-wrench nav-icon"></i><span class="nav-label">Báo hỏng &amp; Bảo trì</span></a>
                    `}
                </div>

                ${isManager ? `
                <div class="nav-group">
                    <div class="nav-group-header"><span>5. Nhân sự &amp; Kỹ thuật</span></div>
                    <a href="departments.html" class="${active('Departments')}"><i class="fa-solid fa-sitemap nav-icon"></i><span class="nav-label">Bộ phận</span></a>
                    <a href="employees.html" class="${active('Employees')}"><i class="fa-solid fa-id-card nav-icon"></i><span class="nav-label">Nhân sự</span></a>
                    <a href="maintenance.html" class="${active('Maintenance')}"><i class="fa-solid fa-screwdriver-wrench nav-icon"></i><span class="nav-label">Bảo trì &amp; Kỹ thuật</span></a>
                </div>` : ''}

                ${isAdmin ? `
                <div class="nav-group">
                    <div class="nav-group-header"><span>6. Hệ thống</span></div>
                    <a href="users.html" class="${active('Users')}"><i class="fa-solid fa-user-gear nav-icon"></i><span class="nav-label">Tài khoản</span></a>
                    <a href="roles.html" class="${active('Roles')}"><i class="fa-solid fa-lock nav-icon"></i><span class="nav-label">Phân quyền RBAC</span></a>
                    <a href="settings.html" class="${active('Settings')}"><i class="fa-solid fa-gear nav-icon"></i><span class="nav-label">Cài đặt &amp; Liên hệ</span></a>
                </div>` : ''}
            </div>

            <div class="sidebar-footer">
                <div class="profile-avatar">${esc(initials)}</div>
                <div style="flex:1;overflow:hidden">
                    <div style="font-size:12.5px;font-weight:700;color:#fff;white-space:nowrap;overflow:hidden;text-overflow:ellipsis">${esc(fullName)}</div>
                    <div id="sidebarDeptScope" style="font-size:11px;color:#e8c493">${esc(roleTitle)}</div>
                </div>
                <button type="button" class="collapse-btn" id="btnAdminLogout" title="Đăng xuất"><i class="fa-solid fa-right-from-bracket"></i></button>
            </div>
        </aside>`;

        const headerAction = isManager
            ? `<a href="reservations.html" class="btn-xs btn-navy"><i class="fa-solid fa-calendar-plus"></i> Quản lý đặt phòng</a>`
            : `<a href="front-office.html" class="btn-xs btn-gold"><i class="fa-solid fa-bell-concierge"></i> Tiền sảnh Check-in/out</a>`;

        document.body.innerHTML = `
        <div class="hms-app">
            ${sidebarHtml}
            <div class="main-wrapper">
                <header class="top-header">
                    <div class="header-left">
                        <button type="button" class="mobile-menu-btn" onclick="document.getElementById('sidebar').classList.toggle('open')"><i class="fa-solid fa-bars"></i></button>
                        <div class="breadcrumb-bar">
                            <span class="breadcrumb-group">${esc(breadcrumbGroup)}</span>
                            <i class="fa-solid fa-chevron-right breadcrumb-sep" style="font-size:10px"></i>
                            <strong>${esc(title)}</strong>
                        </div>
                    </div>
                    <div class="header-right" style="display:flex;align-items:center;gap:10px">
                        <a href="../test/index.html" target="_blank" class="btn-xs btn-soft">
                            <i class="fa-solid fa-arrow-up-right-from-square"></i> Trang khách hàng
                        </a>
                        ${headerAction}
                    </div>
                </header>
                <main class="main-content">
                    ${alertHtml}
                    ${bodyHtml}
                </main>
            </div>
        </div>`;

        const logoutBtn = document.getElementById('btnAdminLogout');
        if (logoutBtn) logoutBtn.addEventListener('click', () => A.logout());
    }

    // Helper lookups
    function byId(list, key, id) {
        return list.find(x => Number(x[key]) === Number(id)) || null;
    }

    function updateBookingStatus(bookingId, status, assignRoomId, redirectTo) {
        const db = A.getDb();
        const booking = byId(db.bookings, 'BookingId', bookingId);
        if (!booking) return;
        booking.Status = status;
        booking.UpdatedAt = new Date().toISOString();

        const br = db.bookingRooms.find(x => x.BookingId === booking.BookingId);
        if (br && assignRoomId) {
            br.RoomId = Number(assignRoomId);
        }
        const room = br && br.RoomId ? byId(db.rooms, 'RoomId', br.RoomId) : null;
        if (room) {
            if (status === 'Confirmed') room.Status = 'Reserved';
            else if (status === 'CheckedIn') room.Status = 'Occupied';
            else if (status === 'CheckedOut') {
                room.Status = 'Dirty';
                db.housekeepingTasks.push({
                    HousekeepingTaskId: A.nextId(db.housekeepingTasks, 'HousekeepingTaskId'),
                    RoomId: room.RoomId,
                    AssignedStaff: room.HousekeepingStaff || 'Phạm Thị Thu Hà',
                    TaskType: 'Dọn trả phòng',
                    Priority: 'Cao',
                    Status: 'Chờ dọn',
                    Notes: `Phòng vừa trả từ đơn ${booking.BookingCode}`,
                    ScheduledDate: new Date().toISOString(),
                    CompletedAt: null
                });
            } else if (status === 'Cancelled' && room.Status === 'Reserved') {
                room.Status = 'Available';
            }
        }
        A.saveDb(db);
        A.setFlash('success', `Đã cập nhật đơn ${booking.BookingCode} → ${A.bookingStatusMeta(status).label}.`);
        window.location.href = redirectTo || window.location.href;
    }

    // ==================== PAGE RENDERERS ====================

    function renderHome(session) {
        const db = A.getDb();
        const rooms = [...db.rooms].sort((a, b) => a.RoomNumber.localeCompare(b.RoomNumber));
        const bookings = [...db.bookings].sort((a, b) => new Date(b.CreatedAt) - new Date(a.CreatedAt));
        const totalRooms = rooms.length;
        const availableRooms = rooms.filter(r => r.Status === 'Available').length;
        const occupiedRooms = rooms.filter(r => r.Status === 'Occupied').length;
        const occupancy = totalRooms > 0 ? Math.round((occupiedRooms * 1000) / totalRooms) / 10 : 0;
        const pendingBookings = bookings.filter(b => b.Status === 'Pending').length;
        const totalRevenue = db.invoices.reduce((s, i) => s + Number(i.TotalAmount || 0), 0);

        const revMap = new Map();
        db.bookingRooms.forEach(br => {
            const bk = byId(db.bookings, 'BookingId', br.BookingId);
            if (!bk || bk.Status === 'Cancelled') return;
            const rt = byId(db.roomTypes, 'RoomTypeId', br.RoomTypeId);
            const label = rt ? rt.Name : 'Khác';
            revMap.set(label, (revMap.get(label) || 0) + Number(br.LineTotal || 0));
        });
        const chartLabels = Array.from(revMap.keys());
        const chartRevenues = Array.from(revMap.values());

        const roomTiles = rooms.map(r => {
            const rt = byId(db.roomTypes, 'RoomTypeId', r.RoomTypeId);
            const m = A.roomStatusMeta(r.Status);
            return `
            <a href="room-details.html?id=${r.RoomId}" style="text-decoration:none;border:1px solid #e6dfd3;border-radius:10px;padding:10px 8px;text-align:center;background:#faf6f0">
                <div style="font-weight:700;color:#001326;font-size:13.5px">${esc(r.RoomNumber)}</div>
                <div style="font-size:10.5px;color:#5c574d;margin:2px 0">${esc(rt ? rt.Category : '')}</div>
                <span class="hms-badge ${m.css}" style="font-size:10px;padding:2px 6px">${esc(m.label)}</span>
            </a>`;
        }).join('');

        const bookingRows = bookings.slice(0, 8).map(b => {
            const g = byId(db.guests, 'GuestId', b.GuestId);
            const brs = db.bookingRooms.filter(x => x.BookingId === b.BookingId);
            const rtSummary = brs.map(x => {
                const rt = byId(db.roomTypes, 'RoomTypeId', x.RoomTypeId);
                return `${rt ? rt.Name : ''} ×${x.Quantity}`;
            }).join(', ');
            const st = A.bookingStatusMeta(b.Status);
            return `
            <tr>
                <td><strong>${esc(b.BookingCode)}</strong></td>
                <td>${esc(g ? g.FullName : '')}<br/><small style="color:#5c574d">${esc(g ? g.Phone : '')}</small></td>
                <td>${esc(rtSummary)}</td>
                <td>${A.formatDate(b.CheckInDate, false)} → ${A.formatDate(b.CheckOutDate, true)}</td>
                <td><strong>${A.formatVnd(b.TotalAmount)}</strong></td>
                <td><span class="hms-badge ${st.css}">${esc(st.label)}</span></td>
                <td>
                    <div class="hms-actions">
                        <a href="reservation-details.html?id=${b.BookingId}" class="btn-xs btn-soft">Chi tiết</a>
                        ${b.Status === 'Pending' ? `<button type="button" class="btn-xs btn-navy" data-confirm-booking="${b.BookingId}">Xác nhận</button>` : ''}
                    </div>
                </td>
            </tr>`;
        }).join('');

        const bodyHtml = `
        <div class="page-title-block" style="margin-bottom:20px;display:flex;justify-content:space-between;align-items:flex-end;flex-wrap:wrap;gap:12px">
            <div>
                <h2 style="font-size:24px;margin-bottom:4px">Tổng quan Khách sạn Công Chúa 5★</h2>
                <p style="color:#5c574d;font-size:13px">Dữ liệu vận hành trực tiếp từ hệ thống đặt phòng, buồng phòng và tài chính.</p>
            </div>
            <div class="hms-actions">
                <a href="reservations.html" class="btn-xs btn-navy"><i class="fa-solid fa-calendar-check"></i> Xử lý đơn (${pendingBookings} chờ)</a>
                <a href="room-create.html" class="btn-xs btn-gold"><i class="fa-solid fa-plus"></i> Thêm phòng</a>
            </div>
        </div>

        <div class="hms-grid-4">
            <div class="hms-kpi">
                <div class="hms-kpi-icon"><i class="fa-solid fa-bed"></i></div>
                <div><div class="hms-kpi-label">Phòng sẵn sàng / Tổng</div><div class="hms-kpi-val">${availableRooms} / ${totalRooms}</div></div>
            </div>
            <div class="hms-kpi">
                <div class="hms-kpi-icon"><i class="fa-solid fa-key"></i></div>
                <div><div class="hms-kpi-label">Công suất lấp đầy</div><div class="hms-kpi-val">${occupancy}% (${occupiedRooms} phòng)</div></div>
            </div>
            <div class="hms-kpi">
                <div class="hms-kpi-icon"><i class="fa-solid fa-clock"></i></div>
                <div><div class="hms-kpi-label">Đơn chờ xác nhận</div><div class="hms-kpi-val">${pendingBookings} đơn</div></div>
            </div>
            <div class="hms-kpi">
                <div class="hms-kpi-icon"><i class="fa-solid fa-coins"></i></div>
                <div><div class="hms-kpi-label">Tổng doanh thu ghi nhận</div><div class="hms-kpi-val">${A.formatVnd(totalRevenue)}</div></div>
            </div>
        </div>

        <div class="hms-grid-2">
            <div class="hms-card">
                <div class="hms-card-head">
                    <h3>Doanh thu theo hạng phòng</h3>
                    <a href="revenue.html" class="btn-xs btn-soft">Chi tiết →</a>
                </div>
                <canvas id="revenueChart" height="160"></canvas>
            </div>

            <div class="hms-card">
                <div class="hms-card-head">
                    <h3>Sơ đồ trạng thái phòng (${totalRooms})</h3>
                    <a href="front-office.html" class="btn-xs btn-soft">Tiền sảnh →</a>
                </div>
                <div style="display:grid;grid-template-columns:repeat(auto-fill,minmax(92px,1fr));gap:8px">
                    ${roomTiles}
                </div>
            </div>
        </div>

        <div class="hms-card">
            <div class="hms-card-head">
                <h3>Yêu cầu đặt phòng mới nhất</h3>
                <a href="reservations.html" class="btn-xs btn-soft">Xem tất cả (${bookings.length})</a>
            </div>
            <div class="hms-table-wrap">
                <table class="hms-table">
                    <thead>
                        <tr><th>Mã đơn</th><th>Khách hàng</th><th>Hạng phòng</th><th>Lưu trú</th><th>Tổng tiền</th><th>Trạng thái</th><th>Thao tác</th></tr>
                    </thead>
                    <tbody>${bookingRows}</tbody>
                </table>
            </div>
        </div>`;

        renderShell(session, 'home', 'Bảng điều khiển (Dashboard)', bodyHtml);

        document.querySelectorAll('[data-confirm-booking]').forEach(btn => {
            btn.addEventListener('click', () => updateBookingStatus(btn.dataset.confirmBooking, 'Confirmed', null, 'reservations.html'));
        });

        const ctx = document.getElementById('revenueChart');
        if (ctx && typeof window.Chart === 'function') {
            new window.Chart(ctx, {
                type: 'bar',
                data: {
                    labels: chartLabels,
                    datasets: [{
                        label: 'Doanh thu (VNĐ)',
                        data: chartRevenues,
                        backgroundColor: ['#001326', '#8C6D46', '#14283D', '#C99C5E'],
                        borderRadius: 8
                    }]
                },
                options: { plugins: { legend: { display: false } }, scales: { y: { beginAtZero: true } } }
            });
        }
    }

    function renderRevenue(session, activePeriod = 'tatca') {
        const db = A.getDb();
        const periods = [
            { id: 'homnay', label: 'Hôm nay' },
            { id: 'homqua', label: 'Hôm qua' },
            { id: 'tuannay', label: 'Tuần T2–CN' },
            { id: '7ngay', label: '7 ngày' },
            { id: 'thangnay', label: 'Tháng này' },
            { id: '30ngay', label: '30 ngày' },
            { id: 'namnay', label: 'Năm nay' },
            { id: 'tatca', label: 'Tất cả' }
        ];
        const now = new Date();
        const today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
        const addDays = (d, n) => new Date(d.getFullYear(), d.getMonth(), d.getDate() + n);
        let fromDate = null, toDate = null;
        if (activePeriod === 'homnay') { fromDate = today; toDate = addDays(today, 1); }
        else if (activePeriod === 'homqua') { fromDate = addDays(today, -1); toDate = today; }
        else if (activePeriod === 'tuannay') {
            const diff = (today.getDay() + 6) % 7;
            fromDate = addDays(today, -diff);
            toDate = addDays(fromDate, 7);
        } else if (activePeriod === '7ngay') { fromDate = addDays(today, -6); toDate = addDays(today, 1); }
        else if (activePeriod === 'thangnay') {
            fromDate = new Date(today.getFullYear(), today.getMonth(), 1);
            toDate = new Date(today.getFullYear(), today.getMonth() + 1, 1);
        } else if (activePeriod === '30ngay') { fromDate = addDays(today, -29); toDate = addDays(today, 1); }
        else if (activePeriod === 'namnay') {
            fromDate = new Date(today.getFullYear(), 0, 1);
            toDate = new Date(today.getFullYear() + 1, 0, 1);
        }

        const bookings = db.bookings.filter(b => {
            if (b.Status === 'Cancelled') return false;
            if (!fromDate || !toDate) return true;
            const dt = new Date(b.CreatedAt || b.CheckInDate);
            return dt >= fromDate && dt < toDate;
        });
        const totalRevenue = bookings.reduce((s, b) => s + Number(b.TotalAmount || 0), 0);
        const avgVal = bookings.length ? totalRevenue / bookings.length : 0;

        const byRtMap = new Map();
        bookings.forEach(b => {
            db.bookingRooms.filter(x => x.BookingId === b.BookingId).forEach(br => {
                const rt = byId(db.roomTypes, 'RoomTypeId', br.RoomTypeId);
                const key = rt ? rt.Name : 'Khác';
                const cur = byRtMap.get(key) || { name: key, qty: 0, total: 0 };
                cur.qty += Number(br.Quantity || 0);
                cur.total += Number(br.LineTotal || 0);
                byRtMap.set(key, cur);
            });
        });
        const byRoomType = Array.from(byRtMap.values()).sort((a, b) => b.total - a.total);

        const bySrcMap = new Map();
        bookings.forEach(b => {
            const key = b.Source || 'Khác';
            const cur = bySrcMap.get(key) || { name: key, count: 0, total: 0 };
            cur.count += 1;
            cur.total += Number(b.TotalAmount || 0);
            bySrcMap.set(key, cur);
        });
        const bySource = Array.from(bySrcMap.values());

        const pillsHtml = periods.map(p => {
            const isAct = p.id === activePeriod;
            const style = isAct
                ? 'background:#dc2626;border:1px solid #ef4444;color:#fff;box-shadow:0 0 12px rgba(220,38,38,.45)'
                : 'background:#1e2430;border:1px solid #334155;color:#e2e8f0';
            return `<button type="button" data-rev-period="${p.id}" style="padding:7px 14px;border-radius:10px;font-size:13px;font-weight:600;cursor:pointer;${style}">${p.label}</button>`;
        }).join('');

        const bodyHtml = `
        <div style="display:flex;flex-wrap:wrap;align-items:center;gap:8px;background:#0f172a;border:1px solid #1e293b;border-radius:14px;padding:12px 18px;margin-bottom:20px">
            <span style="font-size:13px;font-weight:500;color:#94a3b8;margin-right:4px">Thời gian:</span>
            ${pillsHtml}
        </div>
        <div class="hms-grid-4">
            <div class="hms-kpi"><div class="hms-kpi-icon"><i class="fa-solid fa-money-bill-trend-up"></i></div><div><div class="hms-kpi-label">Tổng doanh thu đặt phòng</div><div class="hms-kpi-val">${A.formatVnd(totalRevenue)}</div></div></div>
            <div class="hms-kpi"><div class="hms-kpi-icon"><i class="fa-solid fa-calendar-check"></i></div><div><div class="hms-kpi-label">Đơn hợp lệ</div><div class="hms-kpi-val">${bookings.length} đơn</div></div></div>
            <div class="hms-kpi"><div class="hms-kpi-icon"><i class="fa-solid fa-chart-pie"></i></div><div><div class="hms-kpi-label">Giá trị đơn trung bình</div><div class="hms-kpi-val">${A.formatVnd(avgVal)}</div></div></div>
        </div>
        <div class="hms-grid-2">
            <div class="hms-card">
                <div class="hms-card-head"><h3>Doanh thu theo Hạng phòng</h3></div>
                <table class="hms-table">
                    <thead><tr><th>Hạng phòng</th><th>Lượt phòng</th><th>Doanh thu</th></tr></thead>
                    <tbody>${byRoomType.length ? byRoomType.map(x => `<tr><td><strong>${esc(x.name)}</strong></td><td>${x.qty}</td><td><strong>${A.formatVnd(x.total)}</strong></td></tr>`).join('') : '<tr><td colspan="3" style="text-align:center;color:#64748b;padding:20px">Chưa có đơn đặt phòng nào trong khoảng thời gian này.</td></tr>'}</tbody>
                </table>
            </div>
            <div class="hms-card">
                <div class="hms-card-head"><h3>Doanh thu theo Kênh bán</h3></div>
                <table class="hms-table">
                    <thead><tr><th>Kênh đặt phòng</th><th>Số đơn</th><th>Doanh thu</th></tr></thead>
                    <tbody>${bySource.length ? bySource.map(x => `<tr><td><strong>${esc(x.name)}</strong></td><td>${x.count}</td><td><strong>${A.formatVnd(x.total)}</strong></td></tr>`).join('') : '<tr><td colspan="3" style="text-align:center;color:#64748b;padding:20px">Chưa có đơn đặt phòng nào trong khoảng thời gian này.</td></tr>'}</tbody>
                </table>
            </div>
        </div>`;

        renderShell(session, 'revenue', 'Báo cáo Doanh thu', bodyHtml);
        document.querySelectorAll('[data-rev-period]').forEach(btn => {
            btn.addEventListener('click', () => renderRevenue(session, btn.getAttribute('data-rev-period')));
        });
    }

    function renderFrontOffice(session) {
        const db = A.getDb();
        const arrivals = db.bookings
            .filter(b => b.Status === 'Confirmed' || b.Status === 'Pending')
            .sort((a, b) => new Date(a.CheckInDate) - new Date(b.CheckInDate));
        const inHouse = db.bookings
            .filter(b => b.Status === 'CheckedIn')
            .sort((a, b) => new Date(a.CheckOutDate) - new Date(b.CheckOutDate));
        const rooms = [...db.rooms].sort((a, b) => a.RoomNumber.localeCompare(b.RoomNumber));

        const bodyHtml = `
        <div class="hms-grid-2">
            <div class="hms-card">
                <div class="hms-card-head"><h3>Khách sắp đến / Chờ nhận phòng (${arrivals.length})</h3></div>
                <div class="hms-table-wrap">
                    <table class="hms-table">
                        <thead><tr><th>Mã đơn</th><th>Khách</th><th>Ngày đến</th><th>Thao tác</th></tr></thead>
                        <tbody>
                            ${arrivals.map(b => {
                                const g = byId(db.guests, 'GuestId', b.GuestId);
                                const rts = db.bookingRooms.filter(x => x.BookingId === b.BookingId)
                                    .map(x => (byId(db.roomTypes, 'RoomTypeId', x.RoomTypeId) || {}).Name || '').join(', ');
                                return `<tr>
                                    <td><strong>${esc(b.BookingCode)}</strong></td>
                                    <td>${esc(g ? g.FullName : '')}<br/><small>${esc(rts)}</small></td>
                                    <td>${A.formatDate(b.CheckInDate, true)}</td>
                                    <td><button type="button" class="btn-xs btn-gold" data-fo-status="CheckedIn" data-id="${b.BookingId}">Check-in</button></td>
                                </tr>`;
                            }).join('')}
                        </tbody>
                    </table>
                </div>
            </div>

            <div class="hms-card">
                <div class="hms-card-head"><h3>Khách đang lưu trú (${inHouse.length})</h3></div>
                <div class="hms-table-wrap">
                    <table class="hms-table">
                        <thead><tr><th>Mã đơn</th><th>Khách</th><th>Ngày đi</th><th>Thao tác</th></tr></thead>
                        <tbody>
                            ${inHouse.map(b => {
                                const g = byId(db.guests, 'GuestId', b.GuestId);
                                const rts = db.bookingRooms.filter(x => x.BookingId === b.BookingId)
                                    .map(x => {
                                        const rm = x.RoomId ? byId(db.rooms, 'RoomId', x.RoomId) : null;
                                        const rt = byId(db.roomTypes, 'RoomTypeId', x.RoomTypeId);
                                        return rm ? rm.RoomNumber : (rt ? rt.Name : '');
                                    }).join(', ');
                                return `<tr>
                                    <td><strong>${esc(b.BookingCode)}</strong></td>
                                    <td>${esc(g ? g.FullName : '')}<br/><small>${esc(rts)}</small></td>
                                    <td>${A.formatDate(b.CheckOutDate, true)}</td>
                                    <td><button type="button" class="btn-xs btn-navy" data-fo-status="CheckedOut" data-id="${b.BookingId}">Check-out</button></td>
                                </tr>`;
                            }).join('')}
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <div class="hms-card">
            <div class="hms-card-head"><h3>Bảng phòng trực quan toàn khách sạn (${rooms.length} phòng)</h3></div>
            <div style="display:grid;grid-template-columns:repeat(auto-fill,minmax(150px,1fr));gap:12px">
                ${rooms.map(r => {
                    const m = A.roomStatusMeta(r.Status);
                    const rt = byId(db.roomTypes, 'RoomTypeId', r.RoomTypeId);
                    const bld = byId(db.buildings, 'BuildingId', r.BuildingId);
                    return `
                    <div style="border:1px solid #e6dfd3;border-radius:12px;padding:14px;background:#faf6f0">
                        <div style="display:flex;justify-content:space-between;align-items:center">
                            <strong style="font-size:16px;color:#001326">${esc(r.RoomNumber)}</strong>
                            <span class="hms-badge ${m.css}">${esc(m.label)}</span>
                        </div>
                        <div style="font-size:12px;color:#5c574d;margin:6px 0">${esc(rt ? rt.Name : '')}</div>
                        <div style="font-size:11.5px;color:#765934">${esc(bld ? bld.Code : '')} • ${A.formatVnd(rt ? rt.BasePrice : 0)}</div>
                    </div>`;
                }).join('')}
            </div>
        </div>`;

        renderShell(session, 'front-office', 'Tiền sảnh & Lễ tân', bodyHtml);

        document.querySelectorAll('[data-fo-status]').forEach(btn => {
            btn.addEventListener('click', () => updateBookingStatus(btn.dataset.id, btn.dataset.foStatus, null, 'reservations.html'));
        });
    }

    function renderReservations(session) {
        const db = A.getDb();
        const q = (qs('q') || '').trim();
        const status = qs('status') || 'All';

        let list = [...db.bookings].sort((a, b) => new Date(b.CreatedAt) - new Date(a.CreatedAt));
        if (q) {
            const k = q.toLowerCase();
            list = list.filter(b => {
                const g = byId(db.guests, 'GuestId', b.GuestId);
                return b.BookingCode.toLowerCase().includes(k) ||
                    (g && (g.FullName.toLowerCase().includes(k) || (g.Phone || '').includes(k) || g.Email.toLowerCase().includes(k)));
            });
        }
        if (status && status !== 'All') {
            list = list.filter(b => b.Status === status);
        }

        const roomTypes = db.roomTypes.filter(r => r.IsActive).sort((a, b) => a.BasePrice - b.BasePrice);
        const statuses = [
            ['All', 'Tất cả trạng thái'], ['Pending', 'Chờ xác nhận'], ['Confirmed', 'Đã xác nhận'],
            ['CheckedIn', 'Đang lưu trú'], ['CheckedOut', 'Đã trả phòng'], ['Cancelled', 'Đã hủy']
        ];

        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head">
                <h3><i class="fa-solid fa-calendar-check"></i> Danh sách đặt phòng (${list.length})</h3>
                <form method="get" action="reservations.html" class="hms-actions">
                    <input name="q" value="${esc(q)}" placeholder="Tìm mã đơn, tên, SĐT..." style="padding:7px 11px;border:1px solid #d5c7b2;border-radius:8px;font-size:13px" />
                    <select name="status" style="padding:7px 11px;border:1px solid #d5c7b2;border-radius:8px;font-size:13px">
                        ${statuses.map(([val, lbl]) => `<option value="${val}" ${status === val ? 'selected' : ''}>${lbl}</option>`).join('')}
                    </select>
                    <button type="submit" class="btn-xs btn-navy">Lọc</button>
                </form>
            </div>
            <div class="hms-table-wrap">
                <table class="hms-table">
                    <thead><tr><th>Mã đơn</th><th>Khách hàng</th><th>Hạng phòng &amp; Phòng</th><th>Lưu trú</th><th>Nguồn</th><th>Tổng tiền</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
                    <tbody>
                        ${list.map(b => {
                            const g = byId(db.guests, 'GuestId', b.GuestId);
                            const st = A.bookingStatusMeta(b.Status);
                            const brs = db.bookingRooms.filter(x => x.BookingId === b.BookingId);
                            const roomHtml = brs.map(br => {
                                const rt = byId(db.roomTypes, 'RoomTypeId', br.RoomTypeId);
                                const rm = br.RoomId ? byId(db.rooms, 'RoomId', br.RoomId) : null;
                                return `<div>${esc(rt ? rt.Name : '')} ×${br.Quantity} ${rm ? `<strong style="color:#765934">[${esc(rm.RoomNumber)}]</strong>` : ''}</div>`;
                            }).join('');
                            let actionBtns = `<a href="reservation-details.html?id=${b.BookingId}" class="btn-xs btn-soft">Chi tiết</a>`;
                            if (b.Status === 'Pending') actionBtns += `<button type="button" class="btn-xs btn-navy" data-bk-status="Confirmed" data-id="${b.BookingId}">Xác nhận</button>`;
                            else if (b.Status === 'Confirmed') actionBtns += `<button type="button" class="btn-xs btn-gold" data-bk-status="CheckedIn" data-id="${b.BookingId}">Check-in</button>`;
                            else if (b.Status === 'CheckedIn') actionBtns += `<button type="button" class="btn-xs btn-navy" data-bk-status="CheckedOut" data-id="${b.BookingId}">Check-out</button>`;
                            if (b.Status === 'Pending' || b.Status === 'Confirmed') actionBtns += `<button type="button" class="btn-xs btn-danger-soft" data-bk-status="Cancelled" data-id="${b.BookingId}">Hủy</button>`;
                            return `<tr>
                                <td><strong>${esc(b.BookingCode)}</strong><br/><small style="color:#5c574d">${A.formatDateTime(b.CreatedAt, false)}</small></td>
                                <td>${esc(g ? g.FullName : '')}<br/><small style="color:#5c574d">${esc(g ? g.Phone : '')}</small></td>
                                <td>${roomHtml}</td>
                                <td>${A.formatDate(b.CheckInDate, false)} → ${A.formatDate(b.CheckOutDate, true)}</td>
                                <td>${esc(b.Source)}</td>
                                <td><strong>${A.formatVnd(b.TotalAmount)}</strong></td>
                                <td><span class="hms-badge ${st.css}">${esc(st.label)}</span></td>
                                <td><div class="hms-actions">${actionBtns}</div></td>
                            </tr>`;
                        }).join('')}
                    </tbody>
                </table>
            </div>
        </div>

        <div class="hms-card">
            <div class="hms-card-head"><h3>Tạo đặt phòng trực tiếp tại quầy</h3></div>
            <form id="createBookingForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Họ tên khách *</label><input name="fullName" required /></div>
                    <div class="hms-field"><label>Email *</label><input name="email" type="email" required /></div>
                    <div class="hms-field"><label>Số điện thoại *</label><input name="phone" required /></div>
                    <div class="hms-field"><label>Hạng phòng</label><select name="roomTypeId">${roomTypes.map(rt => `<option value="${rt.RoomTypeId}">${esc(rt.Name)} (${A.formatVnd(rt.BasePrice)})</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Nhận phòng</label><input name="checkIn" type="date" value="${A.todayInputDate(0)}" required /></div>
                    <div class="hms-field"><label>Trả phòng</label><input name="checkOut" type="date" value="${A.todayInputDate(2)}" required /></div>
                    <div class="hms-field"><label>Số phòng</label><input name="quantity" type="number" min="1" max="5" value="1" /></div>
                    <div class="hms-field"><label>Ghi chú</label><input name="specialRequests" placeholder="Yêu cầu đặc biệt..." /></div>
                </div>
                <button type="submit" class="btn-xs btn-navy"><i class="fa-solid fa-plus"></i> Lưu đặt phòng</button>
            </form>
        </div>`;

        renderShell(session, 'reservations', 'Quản lý Đặt phòng', bodyHtml);

        document.querySelectorAll('[data-bk-status]').forEach(btn => {
            btn.addEventListener('click', () => updateBookingStatus(btn.dataset.id, btn.dataset.bkStatus, null, 'reservations.html'));
        });

        document.getElementById('createBookingForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const rt = byId(curDb.roomTypes, 'RoomTypeId', fd.get('roomTypeId'));
            const ci = new Date(fd.get('checkIn'));
            const co = new Date(fd.get('checkOut'));
            if (!rt || isNaN(ci.getTime()) || isNaN(co.getTime()) || co <= ci) {
                A.setFlash('error', 'Thông tin hạng phòng hoặc ngày lưu trú không hợp lệ.');
                window.location.reload();
                return;
            }
            const email = String(fd.get('email')).trim();
            let guest = curDb.guests.find(g => g.Email.toLowerCase() === email.toLowerCase());
            if (!guest) {
                guest = {
                    GuestId: A.nextId(curDb.guests, 'GuestId'),
                    UserId: null,
                    FullName: String(fd.get('fullName')).trim(),
                    Email: email,
                    Phone: String(fd.get('phone')).trim(),
                    IdNumber: '',
                    Nationality: 'Việt Nam',
                    Address: '',
                    LoyaltyTier: 'Member',
                    LoyaltyPoints: 0,
                    Preferences: '',
                    CreatedAt: new Date().toISOString()
                };
                curDb.guests.push(guest);
            }
            const nights = Math.max(1, Math.round((co - ci) / 86400000));
            const qty = Math.max(1, Number(fd.get('quantity')) || 1);
            const sub = Number(rt.BasePrice) * nights * qty;
            const tax = Math.round(sub * 0.1);
            const candidate = curDb.rooms.find(r => r.RoomTypeId === rt.RoomTypeId && r.Status === 'Available');
            const bookingId = A.nextId(curDb.bookings, 'BookingId');
            const code = A.generateCode('CC', true);
            curDb.bookings.push({
                BookingId: bookingId,
                BookingCode: code,
                GuestId: guest.GuestId,
                CheckInDate: ci.toISOString(),
                CheckOutDate: co.toISOString(),
                Adults: 2, Children: 0,
                SubTotal: sub, TaxAmount: tax, DiscountAmount: 0, TotalAmount: sub + tax, DepositAmount: 0,
                Status: 'Confirmed', Source: 'Khách lẻ tại quầy', PaymentMethod: 'Thanh toán tại khách sạn',
                SpecialRequests: String(fd.get('specialRequests') || '').trim(),
                CreatedAt: new Date().toISOString()
            });
            curDb.bookingRooms.push({
                BookingRoomId: A.nextId(curDb.bookingRooms, 'BookingRoomId'),
                BookingId: bookingId, RoomTypeId: rt.RoomTypeId, RoomId: candidate ? candidate.RoomId : null,
                Quantity: qty, Nights: nights, UnitPrice: rt.BasePrice, LineTotal: sub
            });
            curDb.invoices.push({
                InvoiceId: A.nextId(curDb.invoices, 'InvoiceId'),
                InvoiceCode: A.generateCode('HD', false),
                BookingId: bookingId, RoomCharges: sub, ServiceCharges: 0, TaxAmount: tax, DiscountAmount: 0,
                TotalAmount: sub + tax, PaidAmount: 0, Status: 'Unpaid', IssuedAt: new Date().toISOString(), Notes: ''
            });
            A.saveDb(curDb);
            A.setFlash('success', `Đã tạo đơn đặt phòng ${code}.`);
            window.location.href = 'reservations.html';
        });
    }

    function renderReservationDetails(session) {
        const db = A.getDb();
        const id = Number(qs('id'));
        const booking = byId(db.bookings, 'BookingId', id) || db.bookings[0];
        if (!booking) {
            renderShell(session, 'reservation-details', 'Đơn đặt phòng', '<div class="hms-card"><p>Không tìm thấy đơn đặt phòng.</p></div>');
            return;
        }
        const g = byId(db.guests, 'GuestId', booking.GuestId);
        const st = A.bookingStatusMeta(booking.Status);
        const availRooms = db.rooms.filter(r => r.IsActive).sort((a, b) => a.RoomNumber.localeCompare(b.RoomNumber));
        const statuses = ['Pending', 'Confirmed', 'CheckedIn', 'CheckedOut', 'Cancelled'];

        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head">
                <h3>Đơn ${esc(booking.BookingCode)} — <span class="hms-badge ${st.css}">${esc(st.label)}</span></h3>
                <a href="reservations.html" class="btn-xs btn-soft">← Quay lại danh sách</a>
            </div>
            <div class="hms-grid-2">
                <div>
                    <p><strong>Khách hàng:</strong> ${esc(g ? g.FullName : '')}</p>
                    <p><strong>Email / SĐT:</strong> ${esc(g ? g.Email : '')} • ${esc(g ? g.Phone : '')}</p>
                    <p><strong>CCCD / Quốc tịch:</strong> ${esc((g && g.IdNumber) || '—')} • ${esc(g ? g.Nationality : '')}</p>
                    <p><strong>Yêu cầu đặc biệt:</strong> ${esc(booking.SpecialRequests || 'Không có')}</p>
                </div>
                <div>
                    <p><strong>Lưu trú:</strong> ${A.formatDate(booking.CheckInDate, true)} → ${A.formatDate(booking.CheckOutDate, true)}</p>
                    <p><strong>Nguồn / Thanh toán:</strong> ${esc(booking.Source)} • ${esc(booking.PaymentMethod)}</p>
                    <p><strong>Tiền phòng + Thuế (10%):</strong> ${A.formatVnd(booking.SubTotal)} + ${A.formatVnd(booking.TaxAmount)}</p>
                    <p><strong>Tổng cộng:</strong> <strong style="color:#001326;font-size:16px">${A.formatVnd(booking.TotalAmount)}</strong></p>
                </div>
            </div>

            <form id="updateBookingForm" style="margin-top:16px;padding-top:16px;border-top:1px solid #f0e9de" class="hms-form-row">
                <div class="hms-field">
                    <label>Gán phòng vật lý</label>
                    <select name="assignRoomId">
                        <option value="">— Giữ nguyên —</option>
                        ${availRooms.map(r => {
                            const rt = byId(db.roomTypes, 'RoomTypeId', r.RoomTypeId);
                            return `<option value="${r.RoomId}">${esc(r.RoomNumber)} — ${esc(rt ? rt.Name : '')} (${esc(A.roomStatusMeta(r.Status).label)})</option>`;
                        }).join('')}
                    </select>
                </div>
                <div class="hms-field">
                    <label>Cập nhật trạng thái</label>
                    <select name="status">
                        ${statuses.map(s => `<option value="${s}" ${booking.Status === s ? 'selected' : ''}>${esc(A.bookingStatusMeta(s).label)}</option>`).join('')}
                    </select>
                </div>
                <div class="hms-field" style="display:flex;align-items:flex-end">
                    <button type="submit" class="btn-xs btn-navy" style="padding:9px 18px">Cập nhật đơn</button>
                </div>
            </form>
        </div>`;

        renderShell(session, 'reservation-details', `Đơn đặt phòng ${booking.BookingCode}`, bodyHtml);

        document.getElementById('updateBookingForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            updateBookingStatus(booking.BookingId, fd.get('status'), fd.get('assignRoomId') || null, 'reservations.html');
        });
    }

    function renderRooms(session) {
        const db = A.getDb();
        const buildingId = qs('buildingId') ? Number(qs('buildingId')) : null;
        const status = qs('status') || 'All';
        const canManageRooms = hasRole(session, 'Admin') || hasRole(session, 'Manager');

        let rooms = [...db.rooms].sort((a, b) => a.RoomNumber.localeCompare(b.RoomNumber));
        if (buildingId) rooms = rooms.filter(r => r.BuildingId === buildingId);
        if (status && status !== 'All') rooms = rooms.filter(r => r.Status === status);

        const statuses = ['Available', 'Occupied', 'Reserved', 'Dirty', 'Cleaning', 'Maintenance'];

        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head">
                <h3>Danh sách phòng vật lý (${rooms.length})</h3>
                <div class="hms-actions">
                    <form method="get" action="rooms.html" class="hms-actions">
                        <select name="buildingId" style="padding:6px 10px;border:1px solid #d5c7b2;border-radius:8px;font-size:12.5px">
                            <option value="">Tất cả tòa nhà</option>
                            ${db.buildings.map(b => `<option value="${b.BuildingId}" ${buildingId === b.BuildingId ? 'selected' : ''}>${esc(b.Name)}</option>`).join('')}
                        </select>
                        <select name="status" style="padding:6px 10px;border:1px solid #d5c7b2;border-radius:8px;font-size:12.5px">
                            <option value="All">Tất cả trạng thái</option>
                            ${statuses.map(s => `<option value="${s}" ${status === s ? 'selected' : ''}>${esc(A.roomStatusMeta(s).label)}</option>`).join('')}
                        </select>
                        <button type="submit" class="btn-xs btn-soft">Lọc</button>
                    </form>
                    ${canManageRooms ? `<a href="room-create.html" class="btn-xs btn-navy"><i class="fa-solid fa-plus"></i> Thêm phòng</a>` : ''}
                </div>
            </div>
            <div class="hms-table-wrap">
                <table class="hms-table">
                    <thead><tr><th>Số phòng</th><th>Tòa nhà / Tầng</th><th>Hạng phòng</th><th>Giá cơ bản</th><th>Buồng phòng</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
                    <tbody>
                        ${rooms.map(r => {
                            const bld = byId(db.buildings, 'BuildingId', r.BuildingId);
                            const fl = byId(db.floors, 'FloorId', r.FloorId);
                            const rt = byId(db.roomTypes, 'RoomTypeId', r.RoomTypeId);
                            const m = A.roomStatusMeta(r.Status);
                            const actionCol = canManageRooms
                                ? `<a href="room-edit.html?id=${r.RoomId}" class="btn-xs btn-soft">Sửa</a>
                                   <button type="button" class="btn-xs btn-danger-soft" data-del-room="${r.RoomId}" data-room-num="${esc(r.RoomNumber)}">Xóa</button>`
                                : `<select data-quick-status="${r.RoomId}" style="padding:4px 8px;border:1px solid #d5c7b2;border-radius:6px;font-size:12px">
                                      ${statuses.map(s => `<option value="${s}" ${r.Status === s ? 'selected' : ''}>${esc(A.roomStatusMeta(s).label)}</option>`).join('')}
                                   </select>`;
                            return `<tr>
                                <td><strong>${esc(r.RoomNumber)}</strong></td>
                                <td>${esc(bld ? bld.Code : '')} — ${esc(fl ? fl.Name : '')}</td>
                                <td>${esc(rt ? rt.Name : '')}</td>
                                <td>${A.formatVnd(rt ? rt.BasePrice : 0)}</td>
                                <td>${esc(r.HousekeepingStaff || '—')}</td>
                                <td><span class="hms-badge ${m.css}">${esc(m.label)}</span></td>
                                <td>
                                    <div class="hms-actions">
                                        <a href="room-details.html?id=${r.RoomId}" class="btn-xs btn-soft">Xem</a>
                                        ${actionCol}
                                    </div>
                                </td>
                            </tr>`;
                        }).join('')}
                    </tbody>
                </table>
            </div>
        </div>`;

        renderShell(session, 'rooms', 'Quản lý Phòng', bodyHtml);

        document.querySelectorAll('[data-del-room]').forEach(btn => {
            btn.addEventListener('click', () => {
                if (!window.confirm(`Xóa phòng ${btn.dataset.roomNum}?`)) return;
                const curDb = A.getDb();
                curDb.rooms = curDb.rooms.filter(r => r.RoomId !== Number(btn.dataset.delRoom));
                A.saveDb(curDb);
                A.setFlash('success', `Đã xóa phòng ${btn.dataset.roomNum}.`);
                window.location.reload();
            });
        });

        document.querySelectorAll('[data-quick-status]').forEach(sel => {
            sel.addEventListener('change', () => {
                const curDb = A.getDb();
                const room = byId(curDb.rooms, 'RoomId', sel.dataset.quickStatus);
                if (room) {
                    room.Status = sel.value;
                    A.saveDb(curDb);
                    A.setFlash('success', `Đã chuyển trạng thái phòng ${room.RoomNumber} sang ${room.Status}.`);
                    window.location.reload();
                }
            });
        });
    }

    function renderRoomCreate(session) {
        const db = A.getDb();
        const statuses = ['Available', 'Occupied', 'Reserved', 'Dirty', 'Cleaning', 'Maintenance'];
        const bodyHtml = `
        <div class="hms-card" style="max-width:720px">
            <div class="hms-card-head"><h3>Thêm phòng mới</h3><a href="rooms.html" class="btn-xs btn-soft">← Quay lại</a></div>
            <form id="roomCreateForm">
                <div id="formErr" style="color:#b91c1c;margin-bottom:10px;font-size:13px"></div>
                <div class="hms-form-row">
                    <div class="hms-field"><label>Số phòng *</label><input name="RoomNumber" placeholder="A-301" required /></div>
                    <div class="hms-field"><label>Tòa nhà</label><select name="BuildingId">${db.buildings.map(b => `<option value="${b.BuildingId}">${esc(b.Name)}</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Tầng</label><select name="FloorId">${db.floors.map(f => `<option value="${f.FloorId}">${esc(f.Name)}</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Hạng phòng</label><select name="RoomTypeId">${db.roomTypes.map(rt => `<option value="${rt.RoomTypeId}">${esc(rt.Name)}</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Trạng thái</label><select name="Status">${statuses.map(s => `<option value="${s}">${esc(A.roomStatusMeta(s).label)}</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Nhân viên buồng phòng</label><input name="HousekeepingStaff" value="Phạm Thị Thu Hà" /></div>
                </div>
                <div class="hms-field" style="margin-bottom:14px"><label>Ghi chú</label><input name="Notes" /></div>
                <button type="submit" class="btn-xs btn-navy" style="padding:9px 20px">Lưu phòng</button>
            </form>
        </div>`;

        renderShell(session, 'room-create', 'Thêm phòng mới', bodyHtml);

        document.getElementById('roomCreateForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const num = String(fd.get('RoomNumber')).trim();
            if (curDb.rooms.some(r => r.RoomNumber.toLowerCase() === num.toLowerCase())) {
                document.getElementById('formErr').textContent = 'Số phòng này đã tồn tại.';
                return;
            }
            curDb.rooms.push({
                RoomId: A.nextId(curDb.rooms, 'RoomId'),
                RoomNumber: num,
                BuildingId: Number(fd.get('BuildingId')),
                FloorId: Number(fd.get('FloorId')),
                RoomTypeId: Number(fd.get('RoomTypeId')),
                Status: fd.get('Status'),
                HousekeepingStaff: String(fd.get('HousekeepingStaff') || '').trim(),
                Notes: String(fd.get('Notes') || '').trim(),
                IsActive: true
            });
            A.saveDb(curDb);
            A.setFlash('success', `Đã thêm phòng ${num} thành công.`);
            window.location.href = 'rooms.html';
        });
    }

    function renderRoomEdit(session) {
        const db = A.getDb();
        const room = byId(db.rooms, 'RoomId', qs('id')) || db.rooms[0];
        if (!room) return;
        const statuses = ['Available', 'Occupied', 'Reserved', 'Dirty', 'Cleaning', 'Maintenance'];
        const bodyHtml = `
        <div class="hms-card" style="max-width:720px">
            <div class="hms-card-head"><h3>Chỉnh sửa phòng ${esc(room.RoomNumber)}</h3><a href="rooms.html" class="btn-xs btn-soft">← Quay lại</a></div>
            <form id="roomEditForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Số phòng *</label><input name="RoomNumber" value="${esc(room.RoomNumber)}" required /></div>
                    <div class="hms-field"><label>Tòa nhà</label><select name="BuildingId">${db.buildings.map(b => `<option value="${b.BuildingId}" ${b.BuildingId === room.BuildingId ? 'selected' : ''}>${esc(b.Name)}</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Tầng</label><select name="FloorId">${db.floors.map(f => `<option value="${f.FloorId}" ${f.FloorId === room.FloorId ? 'selected' : ''}>${esc(f.Name)}</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Hạng phòng</label><select name="RoomTypeId">${db.roomTypes.map(rt => `<option value="${rt.RoomTypeId}" ${rt.RoomTypeId === room.RoomTypeId ? 'selected' : ''}>${esc(rt.Name)}</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Trạng thái</label><select name="Status">${statuses.map(s => `<option value="${s}" ${s === room.Status ? 'selected' : ''}>${esc(A.roomStatusMeta(s).label)}</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Nhân viên buồng phòng</label><input name="HousekeepingStaff" value="${esc(room.HousekeepingStaff || '')}" /></div>
                </div>
                <div class="hms-field" style="margin-bottom:14px"><label>Ghi chú</label><input name="Notes" value="${esc(room.Notes || '')}" /></div>
                <button type="submit" class="btn-xs btn-navy" style="padding:9px 20px">Lưu thay đổi</button>
            </form>
        </div>`;

        renderShell(session, 'room-edit', `Sửa phòng ${room.RoomNumber}`, bodyHtml);

        document.getElementById('roomEditForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const target = byId(curDb.rooms, 'RoomId', room.RoomId);
            if (!target) return;
            target.RoomNumber = String(fd.get('RoomNumber')).trim();
            target.BuildingId = Number(fd.get('BuildingId'));
            target.FloorId = Number(fd.get('FloorId'));
            target.RoomTypeId = Number(fd.get('RoomTypeId'));
            target.Status = fd.get('Status');
            target.HousekeepingStaff = String(fd.get('HousekeepingStaff') || '').trim();
            target.Notes = String(fd.get('Notes') || '').trim();
            A.saveDb(curDb);
            A.setFlash('success', `Đã cập nhật phòng ${target.RoomNumber}.`);
            window.location.href = 'rooms.html';
        });
    }

    function renderRoomDetails(session) {
        const db = A.getDb();
        const room = byId(db.rooms, 'RoomId', qs('id')) || db.rooms[0];
        if (!room) return;
        const bld = byId(db.buildings, 'BuildingId', room.BuildingId);
        const fl = byId(db.floors, 'FloorId', room.FloorId);
        const rt = byId(db.roomTypes, 'RoomTypeId', room.RoomTypeId);
        const m = A.roomStatusMeta(room.Status);
        const canManageRooms = hasRole(session, 'Admin') || hasRole(session, 'Manager');

        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head">
                <h3>Phòng ${esc(room.RoomNumber)} — <span class="hms-badge ${m.css}">${esc(m.label)}</span></h3>
                <div class="hms-actions">
                    ${canManageRooms ? `<a href="room-edit.html?id=${room.RoomId}" class="btn-xs btn-navy">Chỉnh sửa</a>` : ''}
                    <a href="rooms.html" class="btn-xs btn-soft">← Danh sách phòng</a>
                </div>
            </div>
            <p><strong>Tòa nhà / Tầng:</strong> ${esc(bld ? bld.Name : '')} — ${esc(fl ? fl.Name : '')}</p>
            <p><strong>Hạng phòng:</strong> ${esc(rt ? rt.Name : '')} (${rt ? rt.AreaSqm : 0} m² • ${A.formatVnd(rt ? rt.BasePrice : 0)}/đêm)</p>
            <p><strong>Nhân viên phụ trách:</strong> ${esc(room.HousekeepingStaff || 'Chưa gán')}</p>
            <p><strong>Ghi chú:</strong> ${esc(room.Notes || 'Không có')}</p>
        </div>`;

        renderShell(session, 'room-details', `Chi tiết phòng ${room.RoomNumber}`, bodyHtml);
    }

    function renderRoomTypes(session) {
        const db = A.getDb();
        const list = [...db.roomTypes].sort((a, b) => a.BasePrice - b.BasePrice);
        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head">
                <h3>Hạng phòng Khách sạn Công Chúa (${list.length})</h3>
                <a href="room-type-create.html" class="btn-xs btn-navy"><i class="fa-solid fa-plus"></i> Thêm hạng phòng</a>
            </div>
            <div class="hms-table-wrap">
                <table class="hms-table">
                    <thead><tr><th>Ảnh</th><th>Mã / Tên hạng phòng</th><th>Phân khúc</th><th>Diện tích / Sức chứa</th><th>Giá tiêu chuẩn</th><th>Giá cuối tuần</th><th>Số phòng</th><th>Thao tác</th></tr></thead>
                    <tbody>
                        ${list.map(rt => {
                            const cnt = db.rooms.filter(r => r.RoomTypeId === rt.RoomTypeId).length;
                            return `<tr>
                                <td><img src="${esc(A.resolveImageUrl(rt.ImageUrl))}" alt="${esc(rt.Name)}" style="width:72px;height:48px;object-fit:cover;border-radius:6px" /></td>
                                <td><strong>${esc(rt.Name)}</strong><br/><small style="color:#5c574d">${esc(rt.Code)} • ${esc(rt.ViewType)}</small></td>
                                <td>${esc(rt.Category)}</td>
                                <td>${rt.AreaSqm} m² • ${rt.MaxAdults} NL, ${rt.MaxChildren} TE</td>
                                <td><strong>${A.formatVnd(rt.BasePrice)}</strong></td>
                                <td>${A.formatVnd(rt.WeekendPrice)}</td>
                                <td>${cnt} phòng</td>
                                <td>
                                    <div class="hms-actions">
                                        <a href="room-type-edit.html?id=${rt.RoomTypeId}" class="btn-xs btn-soft">Sửa</a>
                                        <button type="button" class="btn-xs btn-danger-soft" data-del-rt="${rt.RoomTypeId}">Xóa</button>
                                    </div>
                                </td>
                            </tr>`;
                        }).join('')}
                    </tbody>
                </table>
            </div>
        </div>`;

        renderShell(session, 'room-types', 'Hạng phòng & Bảng giá', bodyHtml);

        document.querySelectorAll('[data-del-rt]').forEach(btn => {
            btn.addEventListener('click', () => {
                if (!window.confirm('Xóa hạng phòng này?')) return;
                const curDb = A.getDb();
                const id = Number(btn.dataset.delRt);
                if (curDb.rooms.some(r => r.RoomTypeId === id)) {
                    A.setFlash('error', 'Không thể xóa hạng phòng đang có phòng vật lý liên kết.');
                    window.location.reload();
                    return;
                }
                const rt = byId(curDb.roomTypes, 'RoomTypeId', id);
                curDb.roomTypes = curDb.roomTypes.filter(x => x.RoomTypeId !== id);
                A.saveDb(curDb);
                A.setFlash('success', `Đã xóa hạng phòng ${rt ? rt.Name : ''}.`);
                window.location.reload();
            });
        });
    }

    function renderRoomTypeCreate(session) {
        const bodyHtml = `
        <div class="hms-card" style="max-width:760px">
            <div class="hms-card-head"><h3>Thêm hạng phòng mới</h3><a href="room-types.html" class="btn-xs btn-soft">← Quay lại</a></div>
            <form id="rtCreateForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Mã *</label><input name="Code" placeholder="RT-VIP" required /></div>
                    <div class="hms-field"><label>Tên hạng phòng *</label><input name="Name" required /></div>
                    <div class="hms-field"><label>Phân khúc</label><input name="Category" value="Suite" /></div>
                    <div class="hms-field"><label>Giá cơ bản (VNĐ)</label><input name="BasePrice" type="number" step="50000" required /></div>
                    <div class="hms-field"><label>Giá cuối tuần (VNĐ)</label><input name="WeekendPrice" type="number" step="50000" required /></div>
                    <div class="hms-field"><label>Diện tích (m²)</label><input name="AreaSqm" type="number" value="45" /></div>
                    <div class="hms-field"><label>Số người lớn</label><input name="MaxAdults" type="number" value="2" /></div>
                    <div class="hms-field"><label>Loại giường</label><input name="BedType" value="1 giường King" /></div>
                    <div class="hms-field"><label>Hướng nhìn</label><input name="ViewType" value="Hướng sông Lam" /></div>
                    <div class="hms-field"><label>Đường dẫn ảnh</label><input name="ImageUrl" value="../test/img/room-deluxe-king.jpg" /></div>
                </div>
                <div class="hms-field" style="margin-bottom:12px"><label>Mô tả ngắn</label><textarea name="ShortDescription" rows="2"></textarea></div>
                <button type="submit" class="btn-xs btn-navy" style="padding:9px 20px">Lưu hạng phòng</button>
            </form>
        </div>`;

        renderShell(session, 'room-type-create', 'Thêm hạng phòng', bodyHtml);

        document.getElementById('rtCreateForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const name = String(fd.get('Name')).trim();
            curDb.roomTypes.push({
                RoomTypeId: A.nextId(curDb.roomTypes, 'RoomTypeId'),
                Code: String(fd.get('Code')).trim(),
                Name: name,
                Category: String(fd.get('Category') || 'Suite').trim(),
                BasePrice: Number(fd.get('BasePrice')) || 0,
                WeekendPrice: Number(fd.get('WeekendPrice')) || 0,
                AreaSqm: Number(fd.get('AreaSqm')) || 40,
                MaxAdults: Number(fd.get('MaxAdults')) || 2,
                MaxChildren: 1,
                BedType: String(fd.get('BedType') || '').trim(),
                ViewType: String(fd.get('ViewType') || '').trim(),
                ImageUrl: String(fd.get('ImageUrl') || '../test/img/room-deluxe-king.jpg').trim(),
                ShortDescription: String(fd.get('ShortDescription') || '').trim(),
                Description: '',
                Amenities: '',
                IsFeatured: true,
                IsActive: true
            });
            A.saveDb(curDb);
            A.setFlash('success', `Đã thêm hạng phòng ${name}.`);
            window.location.href = 'room-types.html';
        });
    }

    function renderRoomTypeEdit(session) {
        const db = A.getDb();
        const rt = byId(db.roomTypes, 'RoomTypeId', qs('id')) || db.roomTypes[0];
        if (!rt) return;

        const bodyHtml = `
        <div class="hms-card" style="max-width:760px">
            <div class="hms-card-head"><h3>Chỉnh sửa ${esc(rt.Name)}</h3><a href="room-types.html" class="btn-xs btn-soft">← Quay lại</a></div>
            <form id="rtEditForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Mã *</label><input name="Code" value="${esc(rt.Code)}" required /></div>
                    <div class="hms-field"><label>Tên hạng phòng *</label><input name="Name" value="${esc(rt.Name)}" required /></div>
                    <div class="hms-field"><label>Phân khúc</label><input name="Category" value="${esc(rt.Category)}" /></div>
                    <div class="hms-field"><label>Giá cơ bản (VNĐ)</label><input name="BasePrice" type="number" step="50000" value="${rt.BasePrice}" required /></div>
                    <div class="hms-field"><label>Giá cuối tuần (VNĐ)</label><input name="WeekendPrice" type="number" step="50000" value="${rt.WeekendPrice}" required /></div>
                    <div class="hms-field"><label>Diện tích (m²)</label><input name="AreaSqm" type="number" value="${rt.AreaSqm}" /></div>
                    <div class="hms-field"><label>Số người lớn</label><input name="MaxAdults" type="number" value="${rt.MaxAdults}" /></div>
                    <div class="hms-field"><label>Loại giường</label><input name="BedType" value="${esc(rt.BedType)}" /></div>
                    <div class="hms-field"><label>Hướng nhìn</label><input name="ViewType" value="${esc(rt.ViewType)}" /></div>
                    <div class="hms-field"><label>Đường dẫn ảnh</label><input name="ImageUrl" value="${esc(rt.ImageUrl)}" /></div>
                </div>
                <div class="hms-field" style="margin-bottom:12px"><label>Mô tả ngắn</label><textarea name="ShortDescription" rows="2">${esc(rt.ShortDescription || '')}</textarea></div>
                <div class="hms-field" style="margin-bottom:12px"><label>Mô tả chi tiết</label><textarea name="Description" rows="3">${esc(rt.Description || '')}</textarea></div>
                <button type="submit" class="btn-xs btn-navy" style="padding:9px 20px">Lưu thay đổi</button>
            </form>
        </div>`;

        renderShell(session, 'room-type-edit', `Sửa ${rt.Name}`, bodyHtml);

        document.getElementById('rtEditForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const target = byId(curDb.roomTypes, 'RoomTypeId', rt.RoomTypeId);
            if (!target) return;
            target.Code = String(fd.get('Code')).trim();
            target.Name = String(fd.get('Name')).trim();
            target.Category = String(fd.get('Category') || '').trim();
            target.BasePrice = Number(fd.get('BasePrice')) || 0;
            target.WeekendPrice = Number(fd.get('WeekendPrice')) || 0;
            target.AreaSqm = Number(fd.get('AreaSqm')) || 0;
            target.MaxAdults = Number(fd.get('MaxAdults')) || 2;
            target.BedType = String(fd.get('BedType') || '').trim();
            target.ViewType = String(fd.get('ViewType') || '').trim();
            target.ImageUrl = String(fd.get('ImageUrl') || '').trim();
            target.ShortDescription = String(fd.get('ShortDescription') || '').trim();
            target.Description = String(fd.get('Description') || '').trim();
            A.saveDb(curDb);
            A.setFlash('success', `Đã cập nhật hạng phòng ${target.Name}.`);
            window.location.href = 'room-types.html';
        });
    }

    function renderBuildings(session) {
        const db = A.getDb();
        const list = [...db.buildings].sort((a, b) => a.Code.localeCompare(b.Code));
        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head"><h3>Cơ cấu tòa nhà Khách sạn Công Chúa (${list.length})</h3></div>
            <div class="hms-table-wrap">
                <table class="hms-table">
                    <thead><tr><th>Mã</th><th>Tên tòa nhà</th><th>Số tầng</th><th>Số phòng</th><th>Quản lý</th><th>Trạng thái</th></tr></thead>
                    <tbody>
                        ${list.map(b => {
                            const cnt = db.rooms.filter(r => r.BuildingId === b.BuildingId).length;
                            return `<tr><td><strong>${esc(b.Code)}</strong></td><td>${esc(b.Name)}<br/><small style="color:#5c574d">${esc(b.Description || '')}</small></td><td>${b.TotalFloors} tầng</td><td>${cnt} phòng</td><td>${esc(b.ManagerName)}</td><td><span class="hms-badge badge-success">${esc(b.Status)}</span></td></tr>`;
                        }).join('')}
                    </tbody>
                </table>
            </div>
        </div>
        <div class="hms-card">
            <div class="hms-card-head"><h3>Thêm tòa nhà / phân khu mới</h3></div>
            <form id="buildingForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Mã *</label><input name="Code" placeholder="BLD-E" required /></div>
                    <div class="hms-field"><label>Tên tòa nhà *</label><input name="Name" required /></div>
                    <div class="hms-field"><label>Số tầng</label><input name="TotalFloors" type="number" value="5" /></div>
                    <div class="hms-field"><label>Quản lý</label><input name="ManagerName" /></div>
                    <div class="hms-field"><label>Mô tả</label><input name="Description" /></div>
                </div>
                <button type="submit" class="btn-xs btn-navy">Thêm tòa nhà</button>
            </form>
        </div>`;

        renderShell(session, 'buildings', 'Tòa nhà & Khu phòng', bodyHtml);

        document.getElementById('buildingForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const name = String(fd.get('Name')).trim();
            curDb.buildings.push({
                BuildingId: A.nextId(curDb.buildings, 'BuildingId'),
                Code: String(fd.get('Code')).trim(),
                Name: name,
                TotalFloors: Number(fd.get('TotalFloors')) || 5,
                ManagerName: String(fd.get('ManagerName') || '').trim(),
                Status: 'Đang vận hành',
                Description: String(fd.get('Description') || '').trim()
            });
            A.saveDb(curDb);
            A.setFlash('success', `Đã thêm tòa nhà ${name}.`);
            window.location.reload();
        });
    }

    function renderHousekeeping(session) {
        const db = A.getDb();
        const tasks = [...db.housekeepingTasks].sort((a, b) => new Date(b.ScheduledDate) - new Date(a.ScheduledDate));
        const rooms = [...db.rooms].sort((a, b) => a.RoomNumber.localeCompare(b.RoomNumber));

        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head"><h3>Phiếu dọn phòng hiện tại (${tasks.length})</h3></div>
            <div class="hms-table-wrap">
                <table class="hms-table">
                    <thead><tr><th>Phòng</th><th>Loại công việc</th><th>Nhân viên</th><th>Ưu tiên</th><th>Trạng thái</th><th>Ghi chú</th><th>Thao tác</th></tr></thead>
                    <tbody>
                        ${tasks.map(t => {
                            const r = byId(db.rooms, 'RoomId', t.RoomId);
                            return `<tr>
                                <td><strong>${esc(r ? r.RoomNumber : '')}</strong></td>
                                <td>${esc(t.TaskType)}</td><td>${esc(t.AssignedStaff)}</td><td>${esc(t.Priority)}</td>
                                <td><span class="hms-badge ${t.Status === 'Hoàn thành' ? 'badge-success' : 'badge-warning'}">${esc(t.Status)}</span></td>
                                <td>${esc(t.Notes || '')}</td>
                                <td>${t.Status !== 'Hoàn thành' ? `<button type="button" class="btn-xs btn-navy" data-complete-hk="${t.HousekeepingTaskId}" data-room-id="${t.RoomId}">Đã sạch &amp; Sẵn sàng</button>` : ''}</td>
                            </tr>`;
                        }).join('')}
                    </tbody>
                </table>
            </div>
        </div>
        <div class="hms-card">
            <div class="hms-card-head"><h3>Phân công dọn phòng mới</h3></div>
            <form id="hkForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Phòng</label><select name="roomId">${rooms.map(r => `<option value="${r.RoomId}">${esc(r.RoomNumber)} (${esc(A.roomStatusMeta(r.Status).label)})</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Nhân viên</label><input name="assignedStaff" value="Phạm Thị Thu Hà" required /></div>
                    <div class="hms-field"><label>Loại việc</label><select name="taskType"><option>Dọn trả phòng</option><option>Tổng vệ sinh 5★</option><option>Kiểm tra minibar</option></select></div>
                    <div class="hms-field"><label>Ưu tiên</label><select name="priority"><option>Khẩn cấp</option><option>Cao</option><option>Bình thường</option></select></div>
                    <div class="hms-field"><label>Ghi chú</label><input name="notes" /></div>
                </div>
                <button type="submit" class="btn-xs btn-gold">Giao việc buồng phòng</button>
            </form>
        </div>`;

        renderShell(session, 'housekeeping', 'Buồng phòng (Housekeeping)', bodyHtml);

        document.querySelectorAll('[data-complete-hk]').forEach(btn => {
            btn.addEventListener('click', () => {
                const curDb = A.getDb();
                const room = byId(curDb.rooms, 'RoomId', btn.dataset.roomId);
                const task = byId(curDb.housekeepingTasks, 'HousekeepingTaskId', btn.dataset.completeHk);
                if (room) room.Status = 'Available';
                if (task) { task.Status = 'Hoàn thành'; task.CompletedAt = new Date().toISOString(); }
                A.saveDb(curDb);
                A.setFlash('success', `Phòng ${room ? room.RoomNumber : ''} đã sạch và sẵn sàng đón khách!`);
                window.location.reload();
            });
        });

        document.getElementById('hkForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const roomId = Number(fd.get('roomId'));
            const room = byId(curDb.rooms, 'RoomId', roomId);
            const staff = String(fd.get('assignedStaff')).trim();
            if (room) {
                room.Status = 'Cleaning';
                room.HousekeepingStaff = staff;
                curDb.housekeepingTasks.push({
                    HousekeepingTaskId: A.nextId(curDb.housekeepingTasks, 'HousekeepingTaskId'),
                    RoomId: roomId, AssignedStaff: staff,
                    TaskType: fd.get('taskType'), Priority: fd.get('priority'),
                    Status: 'Đang dọn', Notes: String(fd.get('notes') || '').trim(),
                    ScheduledDate: new Date().toISOString(), CompletedAt: null
                });
                A.saveDb(curDb);
                A.setFlash('success', `Đã phân công dọn phòng ${room.RoomNumber} cho ${staff}.`);
                window.location.reload();
            }
        });
    }

    function renderGuests(session) {
        const db = A.getDb();
        const q = (qs('q') || '').trim();
        let list = [...db.guests].sort((a, b) => (b.LoyaltyPoints || 0) - (a.LoyaltyPoints || 0));
        if (q) {
            const k = q.toLowerCase();
            list = list.filter(g => g.FullName.toLowerCase().includes(k) || g.Email.toLowerCase().includes(k) || (g.Phone || '').includes(k));
        }
        const tiers = ['Member', 'Silver', 'Gold', 'Platinum'];

        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head">
                <h3>Danh sách khách hàng &amp; Hội viên (${list.length})</h3>
                <form method="get" action="guests.html" class="hms-actions">
                    <input name="q" value="${esc(q)}" placeholder="Tìm tên, email, SĐT..." style="padding:7px 11px;border:1px solid #d5c7b2;border-radius:8px;font-size:13px" />
                    <button type="submit" class="btn-xs btn-navy">Tìm</button>
                </form>
            </div>
            <div class="hms-table-wrap">
                <table class="hms-table">
                    <thead><tr><th>Khách hàng</th><th>Liên hệ</th><th>Quốc tịch</th><th>Hạng hội viên</th><th>Điểm</th><th>Số đơn</th><th>Nâng hạng nhanh</th></tr></thead>
                    <tbody>
                        ${list.map(g => {
                            const cnt = db.bookings.filter(b => b.GuestId === g.GuestId).length;
                            return `<tr>
                                <td><strong>${esc(g.FullName)}</strong><br/><small style="color:#5c574d">${esc(g.Preferences || '')}</small></td>
                                <td>${esc(g.Email)}<br/><small>${esc(g.Phone)}</small></td>
                                <td>${esc(g.Nationality)}</td>
                                <td><span class="hms-badge badge-primary">${esc(g.LoyaltyTier)}</span></td>
                                <td><strong>${Number(g.LoyaltyPoints || 0).toLocaleString('vi-VN')}</strong></td>
                                <td>${cnt}</td>
                                <td>
                                    <form class="hms-actions" data-tier-form="${g.GuestId}">
                                        <select name="loyaltyTier" style="padding:4px 8px;border:1px solid #d5c7b2;border-radius:6px;font-size:12px">
                                            ${tiers.map(t => `<option value="${t}" ${g.LoyaltyTier === t ? 'selected' : ''}>${t}</option>`).join('')}
                                        </select>
                                        <button type="submit" class="btn-xs btn-soft">Lưu</button>
                                    </form>
                                </td>
                            </tr>`;
                        }).join('')}
                    </tbody>
                </table>
            </div>
        </div>`;

        renderShell(session, 'guests', 'Hồ sơ Khách hàng (CRM)', bodyHtml);

        document.querySelectorAll('[data-tier-form]').forEach(form => {
            form.addEventListener('submit', e => {
                e.preventDefault();
                const curDb = A.getDb();
                const g = byId(curDb.guests, 'GuestId', form.dataset.tierForm);
                const tier = new FormData(form).get('loyaltyTier');
                if (g) {
                    g.LoyaltyTier = tier;
                    A.saveDb(curDb);
                    A.setFlash('success', `Đã cập nhật hội viên ${g.FullName} → hạng ${tier}.`);
                    window.location.reload();
                }
            });
        });
    }

    function renderRestaurant(session) {
        const db = A.getDb();
        const venues = db.services.filter(s => s.Category === 'Dining');
        const list = [...db.restaurantOrders].sort((a, b) => new Date(b.CreatedAt) - new Date(a.CreatedAt));
        const statuses = ['Đã đặt bàn', 'Đã xác nhận', 'Đang phục vụ', 'Đã thanh toán', 'Đã hủy'];

        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head"><h3>Danh sách đặt bàn &amp; Đơn ẩm thực (${list.length})</h3></div>
            <div class="hms-table-wrap">
                <table class="hms-table">
                    <thead><tr><th>Nhà hàng / Lounge</th><th>Khách hàng</th><th>Thời gian</th><th>Số khách</th><th>Món / Ghi chú</th><th>Tổng tiền</th><th>Trạng thái</th><th>Cập nhật</th></tr></thead>
                    <tbody>
                        ${list.map(o => `<tr>
                            <td><strong>${esc(o.VenueName)}</strong><br/><small>${esc(o.TableOrRoom || '')}</small></td>
                            <td>${esc(o.GuestName)}<br/><small>${esc(o.Phone || '')}</small></td>
                            <td>${A.formatDateTime(o.ReservationTime, true)}</td>
                            <td>${o.GuestsCount} khách</td>
                            <td>${esc(o.OrderItems || '')}</td>
                            <td><strong>${A.formatVnd(o.TotalAmount)}</strong></td>
                            <td><span class="hms-badge badge-info">${esc(o.Status)}</span></td>
                            <td>
                                <form class="hms-actions" data-fb-form="${o.RestaurantOrderId}">
                                    <select name="status" style="padding:4px 8px;border:1px solid #d5c7b2;border-radius:6px;font-size:12px">
                                        ${statuses.map(s => `<option value="${s}" ${o.Status === s ? 'selected' : ''}>${s}</option>`).join('')}
                                    </select>
                                    <button type="submit" class="btn-xs btn-navy">Lưu</button>
                                </form>
                            </td>
                        </tr>`).join('')}
                    </tbody>
                </table>
            </div>
        </div>
        <div class="hms-card">
            <div class="hms-card-head"><h3>Tạo đơn đặt bàn / gọi món mới</h3></div>
            <form id="fbCreateForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Nhà hàng</label><select name="VenueName">${venues.map(v => `<option value="${esc(v.Name)}">${esc(v.Name)}</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Khách hàng *</label><input name="GuestName" required /></div>
                    <div class="hms-field"><label>SĐT</label><input name="Phone" /></div>
                    <div class="hms-field"><label>Bàn / Phòng</label><input name="TableOrRoom" placeholder="Bàn T-01" /></div>
                    <div class="hms-field"><label>Số khách</label><input name="GuestsCount" type="number" value="2" /></div>
                    <div class="hms-field"><label>Tổng tiền (VNĐ)</label><input name="TotalAmount" type="number" value="0" /></div>
                    <div class="hms-field"><label>Món đặt / Ghi chú</label><input name="OrderItems" /></div>
                </div>
                <button type="submit" class="btn-xs btn-navy">Lưu đơn F&amp;B</button>
            </form>
        </div>`;

        renderShell(session, 'restaurant', 'Nhà hàng & Đặt bàn (F&B)', bodyHtml);

        document.querySelectorAll('[data-fb-form]').forEach(form => {
            form.addEventListener('submit', e => {
                e.preventDefault();
                const curDb = A.getDb();
                const o = byId(curDb.restaurantOrders, 'RestaurantOrderId', form.dataset.fbForm);
                const status = new FormData(form).get('status');
                if (o) {
                    o.Status = status;
                    A.saveDb(curDb);
                    A.setFlash('success', `Đã cập nhật đơn F&B #${o.RestaurantOrderId} → ${status}.`);
                    window.location.reload();
                }
            });
        });

        document.getElementById('fbCreateForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const guestName = String(fd.get('GuestName')).trim();
            curDb.restaurantOrders.push({
                RestaurantOrderId: A.nextId(curDb.restaurantOrders, 'RestaurantOrderId'),
                VenueName: fd.get('VenueName'),
                GuestName: guestName,
                Phone: String(fd.get('Phone') || '').trim(),
                TableOrRoom: String(fd.get('TableOrRoom') || '').trim(),
                ReservationTime: new Date().toISOString(),
                GuestsCount: Number(fd.get('GuestsCount')) || 2,
                OrderItems: String(fd.get('OrderItems') || '').trim(),
                TotalAmount: Number(fd.get('TotalAmount')) || 0,
                Status: 'Đã đặt bàn',
                CreatedAt: new Date().toISOString()
            });
            A.saveDb(curDb);
            A.setFlash('success', `Đã tạo đơn đặt bàn / ẩm thực cho khách ${guestName}.`);
            window.location.reload();
        });
    }

    function renderServices(session) {
        const db = A.getDb();
        const list = [...db.services].sort((a, b) => a.Category.localeCompare(b.Category) || a.Name.localeCompare(b.Name));

        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head"><h3>Danh mục Nhà hàng, Spa &amp; Tiện ích (${list.length})</h3></div>
            <div class="hms-table-wrap">
                <table class="hms-table">
                    <thead><tr><th>Mã</th><th>Tên dịch vụ</th><th>Nhóm</th><th>Vị trí / Giờ mở</th><th>Giá</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
                    <tbody>
                        ${list.map(s => `<tr>
                            <td><strong>${esc(s.Code)}</strong></td>
                            <td><strong>${esc(s.Name)}</strong><br/><small style="color:#5c574d">${esc(s.Description || '')}</small></td>
                            <td>${esc(s.Category)}</td>
                            <td>${esc(s.Location)}<br/><small>${esc(s.OpeningHours)}</small></td>
                            <td>${s.Price > 0 ? A.formatVnd(s.Price) : 'Miễn phí'} / ${esc(s.Unit)}</td>
                            <td><span class="hms-badge ${s.IsActive ? 'badge-success' : 'badge-secondary'}">${s.IsActive ? 'Đang mở' : 'Tạm ẩn'}</span></td>
                            <td><button type="button" class="btn-xs btn-soft" data-toggle-sv="${s.ServiceId}">${s.IsActive ? 'Ẩn' : 'Mở'}</button></td>
                        </tr>`).join('')}
                    </tbody>
                </table>
            </div>
        </div>
        <div class="hms-card">
            <div class="hms-card-head"><h3>Thêm dịch vụ mới</h3></div>
            <form id="svCreateForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Tên dịch vụ *</label><input name="Name" required /></div>
                    <div class="hms-field"><label>Nhóm</label><select name="Category"><option>Dining</option><option>Spa</option><option>Wellness</option><option>Events</option><option>Transport</option></select></div>
                    <div class="hms-field"><label>Giá (VNĐ)</label><input name="Price" type="number" value="500000" /></div>
                    <div class="hms-field"><label>Đơn vị</label><input name="Unit" value="Lượt" /></div>
                    <div class="hms-field"><label>Vị trí</label><input name="Location" value="Tòa A" /></div>
                    <div class="hms-field"><label>Giờ mở cửa</label><input name="OpeningHours" value="08:00 - 22:00" /></div>
                </div>
                <button type="submit" class="btn-xs btn-navy">Thêm dịch vụ</button>
            </form>
        </div>`;

        renderShell(session, 'services', 'Quản lý Dịch vụ 5 sao', bodyHtml);

        document.querySelectorAll('[data-toggle-sv]').forEach(btn => {
            btn.addEventListener('click', () => {
                const curDb = A.getDb();
                const sv = byId(curDb.services, 'ServiceId', btn.dataset.toggleSv);
                if (sv) {
                    sv.IsActive = !sv.IsActive;
                    A.saveDb(curDb);
                    A.setFlash('success', `Đã ${sv.IsActive ? 'kích hoạt' : 'tạm ẩn'} dịch vụ ${sv.Name}.`);
                    window.location.reload();
                }
            });
        });

        document.getElementById('svCreateForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const name = String(fd.get('Name')).trim();
            curDb.services.push({
                ServiceId: A.nextId(curDb.services, 'ServiceId'),
                Code: 'SV-' + Math.floor(100 + Math.random() * 900),
                Name: name,
                Category: fd.get('Category'),
                Price: Number(fd.get('Price')) || 0,
                Unit: String(fd.get('Unit') || 'Lượt').trim(),
                Location: String(fd.get('Location') || 'Tòa A').trim(),
                OpeningHours: String(fd.get('OpeningHours') || '08:00 - 22:00').trim(),
                Description: '',
                ImageUrl: '../test/img/facility-spa.jpg',
                IsActive: true
            });
            A.saveDb(curDb);
            A.setFlash('success', `Đã thêm dịch vụ ${name}.`);
            window.location.reload();
        });
    }

    function renderInvoices(session) {
        const db = A.getDb();
        const list = [...db.invoices].sort((a, b) => new Date(b.IssuedAt) - new Date(a.IssuedAt));
        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head"><h3>Danh sách hóa đơn (${list.length})</h3></div>
            <div class="hms-table-wrap">
                <table class="hms-table">
                    <thead><tr><th>Mã hóa đơn</th><th>Mã đặt phòng</th><th>Khách hàng</th><th>Tổng cộng</th><th>Đã thanh toán</th><th>Còn lại</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
                    <tbody>
                        ${list.map(i => {
                            const bk = byId(db.bookings, 'BookingId', i.BookingId);
                            const g = bk ? byId(db.guests, 'GuestId', bk.GuestId) : null;
                            const rem = Math.max(0, Number(i.TotalAmount) - Number(i.PaidAmount));
                            const cls = i.Status === 'Paid' ? 'badge-success' : i.Status === 'Partial' ? 'badge-warning' : 'badge-danger';
                            return `<tr>
                                <td><strong>${esc(i.InvoiceCode)}</strong></td>
                                <td>${esc(bk ? bk.BookingCode : '')}</td>
                                <td>${esc(g ? g.FullName : '')}</td>
                                <td><strong>${A.formatVnd(i.TotalAmount)}</strong></td>
                                <td>${A.formatVnd(i.PaidAmount)}</td>
                                <td>${A.formatVnd(rem)}</td>
                                <td><span class="hms-badge ${cls}">${esc(i.Status)}</span></td>
                                <td><a href="invoice-details.html?id=${i.InvoiceId}" class="btn-xs btn-navy">Chi tiết / Thu tiền</a></td>
                            </tr>`;
                        }).join('')}
                    </tbody>
                </table>
            </div>
        </div>`;

        renderShell(session, 'invoices', 'Hóa đơn & Thanh toán', bodyHtml);
    }

    function renderInvoiceDetails(session) {
        const db = A.getDb();
        const inv = byId(db.invoices, 'InvoiceId', qs('id')) || db.invoices[0];
        if (!inv) return;
        const bk = byId(db.bookings, 'BookingId', inv.BookingId);
        const g = bk ? byId(db.guests, 'GuestId', bk.GuestId) : null;
        const payments = db.payments.filter(p => p.InvoiceId === inv.InvoiceId);
        const rem = Math.max(0, Number(inv.TotalAmount) - Number(inv.PaidAmount));

        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head">
                <h3>Hóa đơn ${esc(inv.InvoiceCode)} — Khách sạn Công Chúa 5★</h3>
                <div class="hms-actions">
                    <button type="button" onclick="window.print()" class="btn-xs btn-soft"><i class="fa-solid fa-print"></i> In hóa đơn</button>
                    <a href="invoices.html" class="btn-xs btn-soft">← Danh sách</a>
                </div>
            </div>
            <div class="hms-grid-2">
                <div>
                    <p><strong>Khách hàng:</strong> ${esc(g ? g.FullName : '')}</p>
                    <p><strong>Mã đặt phòng:</strong> ${esc(bk ? bk.BookingCode : '')}</p>
                    <p><strong>Ngày xuất:</strong> ${A.formatDateTime(inv.IssuedAt, true)}</p>
                </div>
                <div>
                    <p><strong>Tiền phòng:</strong> ${A.formatVnd(inv.RoomCharges)}</p>
                    <p><strong>Dịch vụ / F&amp;B:</strong> ${A.formatVnd(inv.ServiceCharges)}</p>
                    <p><strong>Thuế (10%):</strong> ${A.formatVnd(inv.TaxAmount)}</p>
                    <p><strong>Tổng cộng / Còn nợ:</strong> <strong>${A.formatVnd(inv.TotalAmount)}</strong> / <strong style="color:#b91c1c">${A.formatVnd(rem)}</strong></p>
                </div>
            </div>

            ${rem > 0 ? `
            <form id="recordPayForm" style="margin-top:16px;padding-top:16px;border-top:1px solid #f0e9de" class="hms-form-row">
                <div class="hms-field"><label>Số tiền thu (VNĐ)</label><input name="amount" type="number" value="${rem}" min="1000" required /></div>
                <div class="hms-field"><label>Phương thức</label><select name="paymentMethod"><option>Chuyển khoản QR</option><option>Thẻ tín dụng Visa/Master</option><option>Tiền mặt</option></select></div>
                <div class="hms-field"><label>Ghi chú</label><input name="notes" placeholder="Thu tất toán tại quầy" /></div>
                <div class="hms-field" style="display:flex;align-items:flex-end"><button type="submit" class="btn-xs btn-gold" style="padding:9px 18px">Ghi nhận thanh toán</button></div>
            </form>` : ''}

            <h4 style="margin-top:20px;margin-bottom:8px">Lịch sử giao dịch thanh toán (${payments.length})</h4>
            <table class="hms-table">
                <thead><tr><th>Mã giao dịch</th><th>Thời gian</th><th>Phương thức</th><th>Số tiền</th><th>Ghi chú</th></tr></thead>
                <tbody>
                    ${payments.map(p => `<tr><td>${esc(p.TransactionRef)}</td><td>${A.formatDateTime(p.PaidAt, true)}</td><td>${esc(p.PaymentMethod)}</td><td><strong>${A.formatVnd(p.Amount)}</strong></td><td>${esc(p.Notes || '')}</td></tr>`).join('')}
                </tbody>
            </table>
        </div>`;

        renderShell(session, 'invoice-details', `Hóa đơn ${inv.InvoiceCode}`, bodyHtml);

        const payForm = document.getElementById('recordPayForm');
        if (payForm) {
            payForm.addEventListener('submit', e => {
                e.preventDefault();
                const fd = new FormData(payForm);
                const amount = Number(fd.get('amount')) || 0;
                if (amount <= 0) {
                    A.setFlash('error', 'Số tiền thanh toán không hợp lệ.');
                    window.location.reload();
                    return;
                }
                const curDb = A.getDb();
                const target = byId(curDb.invoices, 'InvoiceId', inv.InvoiceId);
                if (!target) return;
                curDb.payments.push({
                    PaymentId: A.nextId(curDb.payments, 'PaymentId'),
                    InvoiceId: target.InvoiceId,
                    Amount: amount,
                    PaymentMethod: fd.get('paymentMethod'),
                    TransactionRef: A.generateCode('PAY', true),
                    Status: 'Completed',
                    PaidAt: new Date().toISOString(),
                    Notes: String(fd.get('notes') || '').trim()
                });
                target.PaidAmount = Number(target.PaidAmount || 0) + amount;
                target.Status = target.PaidAmount >= target.TotalAmount ? 'Paid' : 'Partial';
                A.saveDb(curDb);
                A.setFlash('success', `Đã ghi nhận thanh toán ${A.formatVnd(amount)} cho hóa đơn ${target.InvoiceCode}.`);
                window.location.reload();
            });
        }
    }

    function renderAccounting(session) {
        const db = A.getDb();
        const payments = [...db.payments].sort((a, b) => new Date(b.PaidAt) - new Date(a.PaidAt));
        const totalCollected = payments.reduce((s, p) => s + Number(p.Amount || 0), 0);
        const totalReceivable = db.invoices.reduce((s, i) => s + Math.max(0, Number(i.TotalAmount) - Number(i.PaidAmount)), 0);
        const monthlyPayroll = db.employees.reduce((s, e) => s + Number(e.BaseSalary || 0), 0);

        const bodyHtml = `
        <div class="hms-grid-4">
            <div class="hms-kpi"><div class="hms-kpi-icon"><i class="fa-solid fa-wallet"></i></div><div><div class="hms-kpi-label">Tổng đã thực thu</div><div class="hms-kpi-val">${A.formatVnd(totalCollected)}</div></div></div>
            <div class="hms-kpi"><div class="hms-kpi-icon"><i class="fa-solid fa-file-invoice"></i></div><div><div class="hms-kpi-label">Công nợ phải thu</div><div class="hms-kpi-val">${A.formatVnd(totalReceivable)}</div></div></div>
            <div class="hms-kpi"><div class="hms-kpi-icon"><i class="fa-solid fa-users"></i></div><div><div class="hms-kpi-label">Quỹ lương hàng tháng</div><div class="hms-kpi-val">${A.formatVnd(monthlyPayroll)}</div></div></div>
        </div>
        <div class="hms-card">
            <div class="hms-card-head"><h3>Sổ nhật ký thu tiền (${payments.length} giao dịch)</h3></div>
            <table class="hms-table">
                <thead><tr><th>Mã GD</th><th>Hóa đơn</th><th>Khách hàng</th><th>Phương thức</th><th>Số tiền</th><th>Ngày thu</th></tr></thead>
                <tbody>
                    ${payments.map(p => {
                        const inv = byId(db.invoices, 'InvoiceId', p.InvoiceId);
                        const bk = inv ? byId(db.bookings, 'BookingId', inv.BookingId) : null;
                        const g = bk ? byId(db.guests, 'GuestId', bk.GuestId) : null;
                        return `<tr><td>${esc(p.TransactionRef)}</td><td>${esc(inv ? inv.InvoiceCode : '')}</td><td>${esc(g ? g.FullName : '')}</td><td>${esc(p.PaymentMethod)}</td><td><strong>${A.formatVnd(p.Amount)}</strong></td><td>${A.formatDateTime(p.PaidAt, true)}</td></tr>`;
                    }).join('')}
                </tbody>
            </table>
        </div>`;

        renderShell(session, 'accounting', 'Kế toán, Dòng tiền & Quỹ lương', bodyHtml);
    }

    function renderInventory(session) {
        const db = A.getDb();
        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head"><h3>Tồn kho vật tư &amp; nguyên liệu (${db.inventories.length})</h3></div>
            <div class="hms-table-wrap">
                <table class="hms-table">
                    <thead><tr><th>SKU</th><th>Tên vật tư</th><th>Nhóm</th><th>Nhà cung cấp</th><th>Tồn kho</th><th>Đơn giá</th><th>Nhập / Xuất nhanh</th></tr></thead>
                    <tbody>
                        ${db.inventories.map(i => {
                            const sup = byId(db.suppliers, 'SupplierId', i.SupplierId);
                            const low = i.QuantityInStock <= i.MinStockLevel;
                            return `<tr>
                                <td><strong>${esc(i.Sku)}</strong></td>
                                <td>${esc(i.Name)} ${low ? '<span class="hms-badge badge-danger">Sắp hết</span>' : ''}</td>
                                <td>${esc(i.Category)}</td>
                                <td>${esc(sup ? sup.Name : '')}</td>
                                <td><strong>${i.QuantityInStock}</strong> ${esc(i.Unit)} <small>(Min: ${i.MinStockLevel})</small></td>
                                <td>${A.formatVnd(i.UnitCost)}</td>
                                <td>
                                    <div class="hms-actions">
                                        <button type="button" class="btn-xs btn-navy" data-stock-id="${i.InventoryId}" data-delta="10">+10</button>
                                        <button type="button" class="btn-xs btn-soft" data-stock-id="${i.InventoryId}" data-delta="-5">-5</button>
                                    </div>
                                </td>
                            </tr>`;
                        }).join('')}
                    </tbody>
                </table>
            </div>
        </div>
        <div class="hms-card">
            <div class="hms-card-head"><h3>Thêm vật tư kho</h3></div>
            <form id="invCreateForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Mã SKU *</label><input name="Sku" required /></div>
                    <div class="hms-field"><label>Tên vật tư *</label><input name="Name" required /></div>
                    <div class="hms-field"><label>Nhóm</label><input name="Category" value="Buồng phòng" /></div>
                    <div class="hms-field"><label>Đơn vị</label><input name="Unit" value="Bộ" /></div>
                    <div class="hms-field"><label>Số lượng</label><input name="QuantityInStock" type="number" value="50" /></div>
                    <div class="hms-field"><label>Đơn giá</label><input name="UnitCost" type="number" value="50000" /></div>
                    <div class="hms-field"><label>Nhà cung cấp</label><select name="SupplierId">${db.suppliers.map(s => `<option value="${s.SupplierId}">${esc(s.Name)}</option>`).join('')}</select></div>
                </div>
                <button type="submit" class="btn-xs btn-navy">Lưu vật tư</button>
            </form>
        </div>`;

        renderShell(session, 'inventory', 'Quản lý Kho vật tư', bodyHtml);

        document.querySelectorAll('[data-stock-id]').forEach(btn => {
            btn.addEventListener('click', () => {
                const curDb = A.getDb();
                const item = byId(curDb.inventories, 'InventoryId', btn.dataset.stockId);
                const delta = Number(btn.dataset.delta);
                if (item) {
                    item.QuantityInStock = Math.max(0, Number(item.QuantityInStock) + delta);
                    item.LastUpdated = new Date().toISOString();
                    A.saveDb(curDb);
                    A.setFlash('success', `Đã cập nhật tồn kho ${item.Name}: ${item.QuantityInStock} ${item.Unit}.`);
                    window.location.reload();
                }
            });
        });

        document.getElementById('invCreateForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const name = String(fd.get('Name')).trim();
            curDb.inventories.push({
                InventoryId: A.nextId(curDb.inventories, 'InventoryId'),
                Sku: String(fd.get('Sku')).trim(),
                Name: name,
                Category: String(fd.get('Category') || 'Buồng phòng').trim(),
                Unit: String(fd.get('Unit') || 'Bộ').trim(),
                QuantityInStock: Number(fd.get('QuantityInStock')) || 0,
                MinStockLevel: 20,
                UnitCost: Number(fd.get('UnitCost')) || 0,
                SupplierId: Number(fd.get('SupplierId')) || null,
                LastUpdated: new Date().toISOString()
            });
            A.saveDb(curDb);
            A.setFlash('success', `Đã thêm vật tư ${name}.`);
            window.location.reload();
        });
    }

    function renderSuppliers(session) {
        const db = A.getDb();
        const list = [...db.suppliers].sort((a, b) => a.Code.localeCompare(b.Code));
        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head"><h3>Danh sách nhà cung cấp (${list.length})</h3></div>
            <table class="hms-table">
                <thead><tr><th>Mã</th><th>Tên nhà cung cấp</th><th>Lĩnh vực</th><th>Liên hệ</th><th>Địa chỉ</th><th>Mặt hàng</th></tr></thead>
                <tbody>${list.map(s => {
                    const cnt = db.inventories.filter(i => i.SupplierId === s.SupplierId).length;
                    return `<tr><td><strong>${esc(s.Code)}</strong></td><td><strong>${esc(s.Name)}</strong></td><td>${esc(s.Category)}</td><td>${esc(s.ContactPerson || '')}<br/><small>${esc(s.Phone)} • ${esc(s.Email || '')}</small></td><td>${esc(s.Address || '')}</td><td>${cnt} SKU</td></tr>`;
                }).join('')}</tbody>
            </table>
        </div>
        <div class="hms-card">
            <div class="hms-card-head"><h3>Thêm nhà cung cấp</h3></div>
            <form id="supForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Tên NCC *</label><input name="Name" required /></div>
                    <div class="hms-field"><label>Lĩnh vực</label><input name="Category" value="Vật tư khách sạn" /></div>
                    <div class="hms-field"><label>Người liên hệ</label><input name="ContactPerson" /></div>
                    <div class="hms-field"><label>Điện thoại</label><input name="Phone" /></div>
                    <div class="hms-field"><label>Email</label><input name="Email" type="email" /></div>
                    <div class="hms-field"><label>Địa chỉ</label><input name="Address" /></div>
                </div>
                <button type="submit" class="btn-xs btn-navy">Thêm NCC</button>
            </form>
        </div>`;

        renderShell(session, 'suppliers', 'Nhà cung cấp', bodyHtml);

        document.getElementById('supForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const name = String(fd.get('Name')).trim();
            curDb.suppliers.push({
                SupplierId: A.nextId(curDb.suppliers, 'SupplierId'),
                Code: 'NCC-' + Math.floor(10 + Math.random() * 89),
                Name: name,
                Category: String(fd.get('Category') || '').trim(),
                ContactPerson: String(fd.get('ContactPerson') || '').trim(),
                Phone: String(fd.get('Phone') || '').trim(),
                Email: String(fd.get('Email') || '').trim(),
                Address: String(fd.get('Address') || '').trim(),
                IsActive: true
            });
            A.saveDb(curDb);
            A.setFlash('success', `Đã thêm nhà cung cấp ${name}.`);
            window.location.reload();
        });
    }

    function renderDepartments(session) {
        const db = A.getDb();
        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head"><h3>Các bộ phận Khách sạn Công Chúa (${db.departments.length})</h3></div>
            <table class="hms-table">
                <thead><tr><th>Mã</th><th>Tên bộ phận</th><th>Trưởng bộ phận</th><th>Nhân sự</th><th>Ngân sách/tháng</th><th>Mô tả</th></tr></thead>
                <tbody>${db.departments.map(d => {
                    const cnt = db.employees.filter(e => e.DepartmentId === d.DepartmentId).length;
                    return `<tr><td><strong>${esc(d.Code)}</strong></td><td><strong>${esc(d.Name)}</strong></td><td>${esc(d.HeadName || '')}</td><td>${cnt} NV</td><td>${A.formatVnd(d.MonthlyBudget)}</td><td>${esc(d.Description || '')}</td></tr>`;
                }).join('')}</tbody>
            </table>
        </div>
        <div class="hms-card">
            <div class="hms-card-head"><h3>Thêm bộ phận mới</h3></div>
            <form id="deptForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Mã *</label><input name="Code" placeholder="SEC" required /></div>
                    <div class="hms-field"><label>Tên bộ phận *</label><input name="Name" required /></div>
                    <div class="hms-field"><label>Trưởng bộ phận</label><input name="HeadName" /></div>
                    <div class="hms-field"><label>Ngân sách tháng</label><input name="MonthlyBudget" type="number" value="150000000" /></div>
                    <div class="hms-field"><label>Mô tả</label><input name="Description" /></div>
                </div>
                <button type="submit" class="btn-xs btn-navy">Thêm bộ phận</button>
            </form>
        </div>`;

        renderShell(session, 'departments', 'Cơ cấu Bộ phận', bodyHtml);

        document.getElementById('deptForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const name = String(fd.get('Name')).trim();
            curDb.departments.push({
                DepartmentId: A.nextId(curDb.departments, 'DepartmentId'),
                Code: String(fd.get('Code')).trim(),
                Name: name,
                HeadName: String(fd.get('HeadName') || '').trim(),
                MonthlyBudget: Number(fd.get('MonthlyBudget')) || 0,
                Description: String(fd.get('Description') || '').trim()
            });
            A.saveDb(curDb);
            A.setFlash('success', `Đã thêm bộ phận ${name}.`);
            window.location.reload();
        });
    }

    function renderEmployees(session) {
        const db = A.getDb();
        const list = [...db.employees].sort((a, b) => a.EmployeeCode.localeCompare(b.EmployeeCode));
        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head"><h3>Danh sách nhân sự Khách sạn Công Chúa (${list.length})</h3></div>
            <div class="hms-table-wrap">
                <table class="hms-table">
                    <thead><tr><th>Mã NV</th><th>Họ và tên</th><th>Bộ phận / Chức vụ</th><th>Liên hệ</th><th>Địa chỉ</th><th>Lương cơ bản</th><th>Thao tác</th></tr></thead>
                    <tbody>
                        ${list.map(e => {
                            const d = byId(db.departments, 'DepartmentId', e.DepartmentId);
                            return `<tr>
                                <td><strong>${esc(e.EmployeeCode)}</strong></td>
                                <td><strong>${esc(e.FullName)}</strong></td>
                                <td>${esc(d ? d.Name : '')}<br/><small style="color:#765934">${esc(e.Position)}</small></td>
                                <td>${esc(e.Email)}<br/><small>${esc(e.Phone)}</small></td>
                                <td>${esc(e.Address || '')}</td>
                                <td>${A.formatVnd(e.BaseSalary)}</td>
                                <td><button type="button" class="btn-xs btn-danger-soft" data-del-emp="${e.EmployeeId}">Xóa</button></td>
                            </tr>`;
                        }).join('')}
                    </tbody>
                </table>
            </div>
        </div>
        <div class="hms-card">
            <div class="hms-card-head"><h3>Thêm nhân sự mới</h3></div>
            <form id="empForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Họ và tên *</label><input name="FullName" required /></div>
                    <div class="hms-field"><label>Bộ phận</label><select name="DepartmentId">${db.departments.map(d => `<option value="${d.DepartmentId}">${esc(d.Name)}</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Chức vụ *</label><input name="Position" required /></div>
                    <div class="hms-field"><label>Email *</label><input name="Email" type="email" placeholder="ten@congchuahotel.vn" required /></div>
                    <div class="hms-field"><label>Số điện thoại</label><input name="Phone" /></div>
                    <div class="hms-field"><label>Lương cơ bản</label><input name="BaseSalary" type="number" value="15000000" /></div>
                </div>
                <button type="submit" class="btn-xs btn-navy">Thêm nhân sự</button>
            </form>
        </div>`;

        renderShell(session, 'employees', 'Quản trị Nhân sự', bodyHtml);

        document.querySelectorAll('[data-del-emp]').forEach(btn => {
            btn.addEventListener('click', () => {
                if (!window.confirm('Xóa nhân sự này?')) return;
                const curDb = A.getDb();
                const emp = byId(curDb.employees, 'EmployeeId', btn.dataset.delEmp);
                curDb.employees = curDb.employees.filter(x => x.EmployeeId !== Number(btn.dataset.delEmp));
                A.saveDb(curDb);
                A.setFlash('success', `Đã xóa nhân sự ${emp ? emp.FullName : ''}.`);
                window.location.reload();
            });
        });

        document.getElementById('empForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const name = String(fd.get('FullName')).trim();
            curDb.employees.push({
                EmployeeId: A.nextId(curDb.employees, 'EmployeeId'),
                EmployeeCode: 'NV-' + Math.floor(100 + Math.random() * 900),
                FullName: name,
                DepartmentId: Number(fd.get('DepartmentId')),
                Position: String(fd.get('Position')).trim(),
                Email: String(fd.get('Email')).trim(),
                Phone: String(fd.get('Phone') || '').trim(),
                Address: 'TP. Vinh, Nghệ An',
                Shift: 'Ca Sáng (07:00 - 15:00)',
                BaseSalary: Number(fd.get('BaseSalary')) || 15000000,
                HireDate: A.todayInputDate(0),
                Status: 'Đang làm việc'
            });
            A.saveDb(curDb);
            A.setFlash('success', `Đã thêm nhân sự ${name}.`);
            window.location.reload();
        });
    }

    function renderMaintenance(session) {
        const db = A.getDb();
        const rooms = [...db.rooms].sort((a, b) => a.RoomNumber.localeCompare(b.RoomNumber));
        const list = [...db.maintenanceRequests].sort((a, b) => new Date(b.CreatedAt) - new Date(a.CreatedAt));

        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head"><h3>Phiếu yêu cầu sửa chữa &amp; bảo trì (${list.length})</h3></div>
            <table class="hms-table">
                <thead><tr><th>Phòng</th><th>Sự cố / Hạng mục</th><th>Ưu tiên</th><th>Kỹ thuật viên</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
                <tbody>
                    ${list.map(m => {
                        const r = m.RoomId ? byId(db.rooms, 'RoomId', m.RoomId) : null;
                        return `<tr>
                            <td><strong>${esc(r ? r.RoomNumber : 'Khu chung')}</strong></td>
                            <td><strong>${esc(m.Title)}</strong><br/><small style="color:#5c574d">${esc(m.Description || '')}</small></td>
                            <td><span class="hms-badge ${m.Priority === 'Khẩn cấp' ? 'badge-danger' : 'badge-warning'}">${esc(m.Priority)}</span></td>
                            <td>${esc(m.AssignedTo || '')}</td>
                            <td><span class="hms-badge ${m.Status === 'Hoàn thành' ? 'badge-success' : 'badge-info'}">${esc(m.Status)}</span></td>
                            <td>${m.Status !== 'Hoàn thành' ? `<button type="button" class="btn-xs btn-navy" data-complete-mt="${m.MaintenanceRequestId}">Hoàn tất</button>` : ''}</td>
                        </tr>`;
                    }).join('')}
                </tbody>
            </table>
        </div>
        <div class="hms-card">
            <div class="hms-card-head"><h3>Tạo phiếu bảo trì mới</h3></div>
            <form id="mtForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Phòng</label><select name="RoomId"><option value="">Khu vực chung</option>${rooms.map(r => `<option value="${r.RoomId}">${esc(r.RoomNumber)}</option>`).join('')}</select></div>
                    <div class="hms-field"><label>Tiêu đề sự cố *</label><input name="Title" required /></div>
                    <div class="hms-field"><label>Ưu tiên</label><select name="Priority"><option>Trung bình</option><option>Khẩn cấp</option><option>Thấp</option></select></div>
                    <div class="hms-field"><label>Kỹ thuật viên</label><input name="AssignedTo" value="Đặng Quốc Tuấn" /></div>
                    <div class="hms-field"><label>Mô tả</label><input name="Description" /></div>
                </div>
                <button type="submit" class="btn-xs btn-navy">Tạo phiếu</button>
            </form>
        </div>`;

        renderShell(session, 'maintenance', 'Kỹ thuật & Bảo trì', bodyHtml);

        document.querySelectorAll('[data-complete-mt]').forEach(btn => {
            btn.addEventListener('click', () => {
                const curDb = A.getDb();
                const req = byId(curDb.maintenanceRequests, 'MaintenanceRequestId', btn.dataset.completeMt);
                if (req) {
                    req.Status = 'Hoàn thành';
                    req.CompletedAt = new Date().toISOString();
                    if (req.RoomId) {
                        const rm = byId(curDb.rooms, 'RoomId', req.RoomId);
                        if (rm && rm.Status === 'Maintenance') rm.Status = 'Available';
                    }
                    A.saveDb(curDb);
                    A.setFlash('success', `Đã hoàn tất phiếu bảo trì #${req.MaintenanceRequestId}.`);
                    window.location.reload();
                }
            });
        });

        document.getElementById('mtForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const roomId = fd.get('RoomId') ? Number(fd.get('RoomId')) : null;
            const title = String(fd.get('Title')).trim();
            const priority = fd.get('Priority');
            curDb.maintenanceRequests.push({
                MaintenanceRequestId: A.nextId(curDb.maintenanceRequests, 'MaintenanceRequestId'),
                RoomId: roomId, Title: title,
                Description: String(fd.get('Description') || '').trim(),
                Priority: priority, Status: 'Đang xử lý',
                AssignedTo: String(fd.get('AssignedTo') || '').trim(),
                CreatedAt: new Date().toISOString(), CompletedAt: null
            });
            if (roomId && priority === 'Khẩn cấp') {
                const rm = byId(curDb.rooms, 'RoomId', roomId);
                if (rm) rm.Status = 'Maintenance';
            }
            A.saveDb(curDb);
            A.setFlash('success', `Đã tạo phiếu bảo trì: ${title}.`);
            window.location.reload();
        });
    }

    function renderUsers(session) {
        const db = A.getDb();
        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head"><h3>Danh sách tài khoản hệ thống (${db.users.length})</h3></div>
            <table class="hms-table">
                <thead><tr><th>Tên đăng nhập</th><th>Họ tên</th><th>Email</th><th>Vai trò</th><th>Trạng thái</th><th>Đăng nhập cuối</th><th>Thao tác</th></tr></thead>
                <tbody>
                    ${db.users.map(u => {
                        const roleNames = (u.RoleIds || []).map(id => (byId(db.roles, 'RoleId', id) || {}).Name).filter(Boolean).join(', ');
                        return `<tr>
                            <td><strong>${esc(u.Username)}</strong></td>
                            <td>${esc(u.FullName)}</td>
                            <td>${esc(u.Email)}</td>
                            <td>${esc(roleNames)}</td>
                            <td><span class="hms-badge ${u.IsActive ? 'badge-success' : 'badge-danger'}">${u.IsActive ? 'Hoạt động' : 'Đã khóa'}</span></td>
                            <td>${u.LastLoginAt ? A.formatDateTime(u.LastLoginAt, true) : '—'}</td>
                            <td>${u.Username !== 'admin' ? `<button type="button" class="btn-xs btn-soft" data-toggle-user="${u.UserId}">${u.IsActive ? 'Khóa' : 'Mở khóa'}</button>` : ''}</td>
                        </tr>`;
                    }).join('')}
                </tbody>
            </table>
        </div>
        <div class="hms-card">
            <div class="hms-card-head"><h3>Tạo tài khoản mới</h3></div>
            <form id="userForm">
                <div class="hms-form-row">
                    <div class="hms-field"><label>Username *</label><input name="username" required /></div>
                    <div class="hms-field"><label>Email *</label><input name="email" type="email" placeholder="user@congchuahotel.vn" required /></div>
                    <div class="hms-field"><label>Họ và tên *</label><input name="fullName" required /></div>
                    <div class="hms-field"><label>Mật khẩu *</label><input name="password" type="password" required /></div>
                    <div class="hms-field"><label>Vai trò</label><select name="roleId">${db.roles.map(r => `<option value="${r.RoleId}">${esc(r.Name)}</option>`).join('')}</select></div>
                </div>
                <button type="submit" class="btn-xs btn-navy">Tạo tài khoản</button>
            </form>
        </div>`;

        renderShell(session, 'users', 'Quản lý Tài khoản', bodyHtml);

        document.querySelectorAll('[data-toggle-user]').forEach(btn => {
            btn.addEventListener('click', () => {
                const curDb = A.getDb();
                const u = byId(curDb.users, 'UserId', btn.dataset.toggleUser);
                if (u && u.Username !== 'admin') {
                    u.IsActive = !u.IsActive;
                    A.saveDb(curDb);
                    A.setFlash('success', `Đã ${u.IsActive ? 'mở khóa' : 'khóa'} tài khoản ${u.Username}.`);
                    window.location.reload();
                }
            });
        });

        document.getElementById('userForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            const username = String(fd.get('username')).trim();
            const email = String(fd.get('email')).trim();
            if (curDb.users.some(u => u.Email.toLowerCase() === email.toLowerCase() || u.Username.toLowerCase() === username.toLowerCase())) {
                A.setFlash('error', 'Tên đăng nhập hoặc email đã tồn tại.');
                window.location.reload();
                return;
            }
            curDb.users.push({
                UserId: A.nextId(curDb.users, 'UserId'),
                Username: username, Email: email,
                FullName: String(fd.get('fullName')).trim(),
                Password: String(fd.get('password')),
                Phone: '', IsActive: true,
                CreatedAt: new Date().toISOString(), LastLoginAt: null,
                RoleIds: [Number(fd.get('roleId'))]
            });
            A.saveDb(curDb);
            A.setFlash('success', `Đã tạo tài khoản ${email}.`);
            window.location.reload();
        });
    }

    function renderRoles(session) {
        const db = A.getDb();
        const bodyHtml = `
        <div class="hms-card">
            <div class="hms-card-head"><h3>Ma trận Vai trò &amp; Phân quyền RBAC (${db.roles.length} vai trò)</h3></div>
            <table class="hms-table">
                <thead><tr><th>Vai trò</th><th>Mô tả</th><th>Số tài khoản</th><th>Quyền được cấp</th></tr></thead>
                <tbody>
                    ${db.roles.map(r => {
                        const uCnt = db.users.filter(u => (u.RoleIds || []).includes(r.RoleId)).length;
                        const perms = db.rolePermissions.filter(rp => rp.RoleId === r.RoleId)
                            .map(rp => byId(db.permissions, 'PermissionId', rp.PermissionId)).filter(Boolean);
                        return `<tr>
                            <td><strong>${esc(r.Name)}</strong></td>
                            <td>${esc(r.Description)}</td>
                            <td>${uCnt}</td>
                            <td>${perms.map(p => `<span class="hms-badge badge-primary" style="margin:2px">${esc(p.Name)}</span>`).join('')}</td>
                        </tr>`;
                    }).join('')}
                </tbody>
            </table>
        </div>`;

        renderShell(session, 'roles', 'Phân quyền RBAC', bodyHtml);
    }

    function renderSettings(session) {
        const db = A.getDb();
        const msgs = [...db.contactMessages].sort((a, b) => new Date(b.CreatedAt) - new Date(a.CreatedAt)).slice(0, 20);
        const bodyHtml = `
        <div class="hms-grid-2">
            <div class="hms-card">
                <div class="hms-card-head"><h3>Cấu hình Khách sạn Công Chúa</h3></div>
                <form id="settingsForm">
                    ${db.hotelSettings.map(s => `
                    <div class="hms-field" style="margin-bottom:12px">
                        <label>${esc(s.Label)} (${esc(s.Key)})</label>
                        <input name="${esc(s.Key)}" value="${esc(s.Value)}" />
                    </div>`).join('')}
                    <button type="submit" class="btn-xs btn-navy" style="padding:9px 20px">Lưu cấu hình</button>
                </form>
            </div>

            <div class="hms-card">
                <div class="hms-card-head"><h3>Tin nhắn từ trang Liên hệ (${msgs.length})</h3></div>
                ${msgs.length === 0 ? `<p style="color:#5c574d">Chưa có tin nhắn liên hệ nào từ khách hàng.</p>` : `
                <div style="display:flex;flex-direction:column;gap:10px">
                    ${msgs.map(m => `
                    <div style="border:1px solid #e6dfd3;border-radius:10px;padding:12px;background:${m.IsRead ? '#fff' : '#faf6f0'}">
                        <div style="display:flex;justify-content:space-between;align-items:center">
                            <strong>${esc(m.FullName)} — ${esc(m.Subject)}</strong>
                            <small style="color:#5c574d">${A.formatDateTime(m.CreatedAt, false)}</small>
                        </div>
                        <div style="font-size:12px;color:#765934;margin:3px 0">${esc(m.Email)} • ${esc(m.Phone || '')}</div>
                        <p style="font-size:13px;margin:6px 0">${esc(m.Message)}</p>
                        ${!m.IsRead ? `<button type="button" class="btn-xs btn-soft" data-mark-read="${m.ContactMessageId}">Đánh dấu đã đọc</button>` : ''}
                    </div>`).join('')}
                </div>`}
            </div>
        </div>`;

        renderShell(session, 'settings', 'Cài đặt hệ thống & Tin nhắn Liên hệ', bodyHtml);

        document.getElementById('settingsForm').addEventListener('submit', e => {
            e.preventDefault();
            const fd = new FormData(e.target);
            const curDb = A.getDb();
            curDb.hotelSettings.forEach(s => {
                if (fd.has(s.Key)) s.Value = String(fd.get(s.Key)).trim();
            });
            A.saveDb(curDb);
            A.setFlash('success', 'Đã lưu cấu hình hệ thống Khách sạn Công Chúa.');
            window.location.reload();
        });

        document.querySelectorAll('[data-mark-read]').forEach(btn => {
            btn.addEventListener('click', () => {
                const curDb = A.getDb();
                const m = byId(curDb.contactMessages, 'ContactMessageId', btn.dataset.markRead);
                if (m) {
                    m.IsRead = true;
                    A.saveDb(curDb);
                    window.location.reload();
                }
            });
        });
    }

    function renderAccessDenied(session) {
        const isManager = hasRole(session, 'Admin') || hasRole(session, 'Manager');
        const roleLabel = hasRole(session, 'Admin')
            ? 'Admin (Quản trị hệ thống)'
            : hasRole(session, 'Manager')
                ? 'Manager (Quản lý khách sạn)'
                : 'Staff (Lễ tân / Vận hành)';
        const homeHref = isManager ? 'index.html' : 'front-office.html';
        const deniedPath = qs('path') || '';

        const bodyHtml = `
        <div class="hms-card" style="max-width:600px;margin:40px auto;text-align:center;padding:36px 28px">
            <div style="width:68px;height:68px;border-radius:50%;background:#fee2e2;color:#b91c1c;display:inline-flex;align-items:center;justify-content:center;font-size:28px;margin-bottom:16px">
                <i class="fa-solid fa-shield-halved"></i>
            </div>
            <h3 style="font-family:'Playfair Display',Georgia,serif;font-size:22px;color:#001326;margin-bottom:8px">
                Truy cập bị từ chối (403)
            </h3>
            <p style="font-size:13.5px;color:#5c574d;line-height:1.65;margin-bottom:14px">
                Tài khoản hiện tại của bạn thuộc vai trò <strong>${esc(roleLabel)}</strong>, không được phân quyền truy cập chức năng này trong hệ thống <strong>Công Chúa HMS</strong>.
            </p>
            ${deniedPath ? `
            <div style="display:inline-block;background:#faf6f0;border:1px solid #e6dfd3;border-radius:8px;padding:6px 14px;font-size:12.5px;color:#765934;margin-bottom:20px">
                Đường dẫn yêu cầu: <code>${esc(deniedPath)}</code>
            </div>` : ''}
            <div style="display:flex;gap:10px;justify-content:center;flex-wrap:wrap;margin-top:8px">
                <a href="${homeHref}" class="btn-xs btn-navy" style="padding:9px 16px;font-size:13px">
                    <i class="fa-solid fa-arrow-left"></i> Quay về khu vực làm việc của tôi
                </a>
                <button type="button" id="btnDeniedLogout" class="btn-xs btn-soft" style="padding:9px 16px;font-size:13px">
                    <i class="fa-solid fa-right-from-bracket"></i> Đăng nhập tài khoản khác
                </button>
            </div>
        </div>`;

        renderShell(session, 'access-denied', 'Không có quyền truy cập (403)', bodyHtml);
        document.getElementById('btnDeniedLogout').addEventListener('click', () => A.logout());
    }

    const RENDERERS = {
        'home': renderHome,
        'revenue': renderRevenue,
        'front-office': renderFrontOffice,
        'reservations': renderReservations,
        'reservation-details': renderReservationDetails,
        'rooms': renderRooms,
        'room-create': renderRoomCreate,
        'room-edit': renderRoomEdit,
        'room-details': renderRoomDetails,
        'room-types': renderRoomTypes,
        'room-type-create': renderRoomTypeCreate,
        'room-type-edit': renderRoomTypeEdit,
        'buildings': renderBuildings,
        'housekeeping': renderHousekeeping,
        'guests': renderGuests,
        'restaurant': renderRestaurant,
        'services': renderServices,
        'invoices': renderInvoices,
        'invoice-details': renderInvoiceDetails,
        'accounting': renderAccounting,
        'inventory': renderInventory,
        'suppliers': renderSuppliers,
        'departments': renderDepartments,
        'employees': renderEmployees,
        'maintenance': renderMaintenance,
        'users': renderUsers,
        'roles': renderRoles,
        'settings': renderSettings,
        'access-denied': renderAccessDenied
    };

    document.addEventListener('DOMContentLoaded', () => {
        const page = document.body.dataset.page;
        if (!page || page === 'login') return;
        const session = checkAuth(page);
        if (!session) return;
        const fn = RENDERERS[page];
        if (fn) fn(session);
    });
})(window, document);
