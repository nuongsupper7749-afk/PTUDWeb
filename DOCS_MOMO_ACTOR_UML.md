# Tài liệu Phân tích & Thiết kế Hệ thống — Tác nhân Ví điện tử MoMo (External Secondary Actor)

> **Lưu ý môi trường:** Dịch vụ `MoMoMockGateway` (`http://localhost:5299`) là **môi trường mô phỏng (Mock Payment Gateway)** phục vụ học tập, đồ án và kiểm thử trên localhost mà không dùng tiền thật. **Không sử dụng cấu hình mô phỏng trong môi trường production.** Khi có tài khoản MoMo Sandbox/Production thật, chỉ cần đổi `MoMo:Endpoint`, `PartnerCode`, `AccessKey`, `SecretKey` qua `dotnet user-secrets` hoặc biến môi trường.

---

## 1. Sơ đồ Use Case (PlantUML)

```plantuml
@startuml
left to right direction
skinparam packageStyle rectangle
skinparam actorStyle awesome

actor "Khách hàng" as Customer
actor "Quản trị viên / Lễ tân" as Staff
actor "Ví điện tử MoMo\n<<Secondary Actor>>" as MoMo

rectangle "Hệ thống Quản lý Khách sạn Công Chúa (CongChua HMS)" {
  usecase "Đặt phòng trực tuyến" as UC_BookRoom
  usecase "Đặt dịch vụ / Nhà hàng" as UC_BookService
  usecase "Thanh toán bằng ví điện tử" as UC_PayMoMo
  usecase "Nhận thông báo kết quả\nthanh toán (Callback/IPN)" as UC_IPN
  usecase "Tra cứu trạng thái giao dịch" as UC_Query
  usecase "Hủy đặt phòng &\nHoàn tiền qua ví điện tử" as UC_Refund
}

Customer --> UC_BookRoom
Customer --> UC_BookService
Customer --> UC_PayMoMo
Customer --> UC_Query

Staff --> UC_Query
Staff --> UC_Refund

UC_BookRoom ..> UC_PayMoMo : <<extend>>
UC_BookService ..> UC_PayMoMo : <<extend>>
UC_PayMoMo ..> UC_IPN : <<include>>

UC_PayMoMo --> MoMo : Gửi yêu cầu thanh toán\n& chuyển hướng xác nhận
MoMo --> UC_IPN : Gửi kết quả giao dịch\n(IPN + chữ ký HMAC-SHA256)
UC_Query --> MoMo : Tra cứu trạng thái giao dịch
UC_Refund --> MoMo : Yêu cầu hoàn tiền giao dịch
@enduml
```

---

## 2. Sơ đồ Tuần tự — Sequence Diagram (PlantUML)

```plantuml
@startuml
autonumber
skinparam sequenceMessageAlign center

actor "Khách hàng" as C
participant "Hệ thống Khách sạn\n(CongChua HMS)" as H
database "Cơ sở dữ liệu\n(SQL Server)" as DB
actor "Ví điện tử MoMo\n(External System\nlocalhost:5299)" as M

C -> H : Chọn đặt phòng / dịch vụ,\nchọn mức trả (Cọc 30% hoặc 100%)\nvà chọn "Ví điện tử MoMo"
activate H

H -> DB : Tạo PaymentTransaction (Status = Pending)\n& Payment (Status = Pending, chưa cộng PaidAmount)
activate DB
DB --> H : Lưu thành công (OrderId duy nhất)
deactivate DB

H -> M : POST /v2/gateway/api/create\n(OrderId, Amount, RedirectUrl, IpnUrl, HMAC-SHA256)
activate M
M -> M : Xác thực chữ ký & khởi tạo phiên thanh toán
M --> H : Trả về ResultCode = 0, PayUrl
deactivate M

H -> DB : Cập nhật PayUrl vào PaymentTransaction
H --> C : HTTP 302 Redirect sang PayUrl của Ví MoMo
deactivate H

C -> M : Mở giao diện xác nhận thanh toán riêng của Ví MoMo\n(Nhập PIN / Xác nhận hoặc Hủy giao dịch)
activate M
M -> M : Xử lý giao dịch (cấp TransId, cập nhật ResultCode)

par Gửi thông báo Server-to-Server (IPN)
  M -> H : POST /api/payments/momo/ipn\n(OrderId, Amount, TransId, ResultCode, Signature)
  activate H
  H -> H : Xác thực chữ ký HMAC-SHA256\nKiểm tra OrderId, khớp Amount, chống trùng lặp (Idempotency)
  alt Kết quả hợp lệ & ResultCode == 0 (Thành công)
    H -> DB : Cập nhật PaymentTransaction = Completed\nPayment = Completed, cộng Invoice.PaidAmount\nCập nhật Booking = Confirmed / Service = Đã đặt cọc|Đã thanh toán
  else ResultCode == 1006 (Khách hủy)
    H -> DB : Cập nhật PaymentTransaction = Cancelled\nPayment = Cancelled (không cộng tiền)
  else ResultCode != 0 (Thất bại / Hết hạn)
    H -> DB : Cập nhật PaymentTransaction = Failed\nPayment = Failed (không cộng tiền)
  end
  H --> M : HTTP 200 OK (hoặc 400 nếu sai chữ ký / sai số tiền)
  deactivate H
and Chuyển hướng trình duyệt khách hàng
  M --> C : HTTP 302 Redirect về /Payment/MoMoReturn?...&signature=...
end
deactivate M

C -> H : GET /Payment/MoMoReturn
activate H
H -> H : Xác thực chữ ký Return URL (Idempotent với IPN)
H -> DB : Đọc trạng thái mới nhất của PaymentTransaction
H --> C : Hiển thị trang Kết quả thanh toán\n(Thành công / Đang chờ / Đã hủy / Thất bại)
deactivate H
@enduml
```

---

## 3. Bảng Đặc tả Use Case: Thanh toán bằng ví điện tử

| Mục | Nội dung chi tiết |
| :--- | :--- |
| **Mã Use Case** | `UC-PAY-MOMO` |
| **Tên Use Case** | Thanh toán bằng ví điện tử MoMo |
| **Tác nhân chính (Primary Actor)** | Khách hàng |
| **Tác nhân phụ (Secondary Actor)** | Ví điện tử MoMo (Hệ thống bên ngoài, giao tiếp qua HTTP API) |
| **Mục tiêu** | Cho phép khách hàng thanh toán đặt cọc (30%) hoặc toàn bộ (100%) cho đơn đặt phòng hoặc đơn đặt dịch vụ thông qua hệ thống Ví điện tử MoMo độc lập, đảm bảo chỉ xác nhận thanh toán khi có kết quả hợp lệ từ ví. |
| **Tiền điều kiện (Pre-conditions)** | - Đơn đặt phòng (`Booking` + `Invoice`) hoặc đơn đặt dịch vụ (`RestaurantOrder`) đã được tạo và còn số tiền cần thanh toán > 0.<br>- Hệ thống khách sạn đã được cấu hình kết nối tới Ví điện tử MoMo (`Endpoint`, `PartnerCode`, `AccessKey`, `SecretKey`). |
| **Hậu điều kiện thành công (Post-conditions)** | - `PaymentTransaction` chuyển sang trạng thái `Completed`, lưu mã `GatewayTransId` do MoMo cấp.<br>- Với Đặt phòng: `Payment` = `Completed`, `Invoice.PaidAmount` tăng đúng bằng số tiền giao dịch, `Invoice.Status` = `Partial` hoặc `Paid`, `Booking.Status` chuyển từ `Pending` sang `Confirmed`.<br>- Với Đặt dịch vụ: `RestaurantOrder.Status` chuyển sang `Đã đặt cọc` (30%) hoặc `Đã thanh toán` (100%). |
| **Hậu điều kiện thất bại / hủy** | - `PaymentTransaction` ở trạng thái `Failed` hoặc `Cancelled` (hoặc `Pending` nếu chưa hoàn tất).<br>- Số tiền đã thu (`Invoice.PaidAmount`) và trạng thái đơn đặt phòng/dịch vụ **không thay đổi**. |
| **Luồng chính (Main Flow)** | 1. Khách hàng chọn mức thanh toán (Đặt cọc 30% hoặc Toàn bộ 100%) và chọn cổng **Ví điện tử MoMo** tại trang `Payment/Checkout`.<br>2. Khách hàng nhấn nút **"Chuyển sang Ví MoMo thanh toán"**.<br>3. Hệ thống khách sạn tạo `PaymentTransaction` (và `Payment` nếu là đặt phòng) ở trạng thái `Pending` với `OrderId` duy nhất.<br>4. Hệ thống khách sạn ký HMAC-SHA256 và gọi `POST /v2/gateway/api/create` sang Ví điện tử MoMo.<br>5. Ví điện tử MoMo xác thực chữ ký, khởi tạo phiên giao dịch và trả về `PayUrl`.<br>6. Hệ thống khách sạn chuyển hướng (Redirect) khách hàng sang giao diện riêng của Ví điện tử MoMo.<br>7. Khách hàng xác nhận thanh toán trên giao diện Ví điện tử MoMo.<br>8. Ví điện tử MoMo xử lý giao dịch, cấp `TransId`, ký HMAC-SHA256 và gửi thông báo kết quả (IPN) tới `POST /api/payments/momo/ipn` của Hệ thống khách sạn.<br>9. Hệ thống khách sạn xác thực chữ ký HMAC-SHA256, kiểm tra tồn tại `OrderId`, đối chiếu khớp `Amount`, kiểm tra chống trùng lặp (Idempotency), rồi cập nhật trạng thái `Completed` vào CSDL.<br>10. Ví điện tử MoMo chuyển hướng khách hàng về `/Payment/MoMoReturn`; hệ thống khách sạn hiển thị biên nhận thanh toán thành công. |
| **Luồng thay thế (Alternative Flows)** | - **A1 — Khách hàng hủy giao dịch trên Ví MoMo:** Tại bước 7, khách hàng chọn hủy. Ví gửi IPN với `ResultCode = 1006`. Hệ thống cập nhật `Status = Cancelled`, không cộng tiền, hiển thị trang kết quả hủy và nút "Thử thanh toán lại".<br>- **A2 — Thanh toán đặt dịch vụ:** Quy trình tương tự đặt phòng nhưng cập nhật bảng `RestaurantOrders` (`Đã đặt cọc` / `Đã thanh toán`).<br>- **A3 — Tra cứu trạng thái giao dịch:** Khi giao dịch còn `Pending` (ví dụ IPN đến chậm), khách hàng hoặc lễ tân bấm **"Tra cứu trạng thái từ Ví MoMo"** (`POST /v2/gateway/api/query`) để đồng bộ trạng thái thực tế.<br>- **A4 — Hoàn tiền khi hủy đặt phòng:** Khi quản trị viên hủy đơn đặt phòng đã thanh toán MoMo, hệ thống gọi `POST /v2/gateway/api/refund` sang Ví MoMo; khi ví trả `ResultCode = 0`, hệ thống cập nhật trạng thái `Refunded` và giảm `Invoice.PaidAmount`. |
| **Luồng ngoại lệ (Exception Flows)** | - **E1 — Mất kết nối với Ví MoMo:** Tại bước 4, không kết nối được tới Ví MoMo -> Hệ thống bắt lỗi mạng, cập nhật giao dịch `Failed` (`ResultCode = -503`), không tự xác nhận thành công, thông báo lỗi cho khách hàng.<br>- **E2 — Thanh toán thất bại trên Ví (không đủ số dư):** Ví gửi IPN `ResultCode = 1001` -> Hệ thống cập nhật `Failed`, giữ nguyên đơn ở trạng thái chờ.<br>- **E3 — Giao dịch hết hạn:** Quá 15 phút không thanh toán -> Ví trả `ResultCode = 1005` -> Hệ thống cập nhật `Failed`.<br>- **E4 — Ví gửi trùng IPN nhiều lần:** Hệ thống phát hiện `Status` đã là `Completed`/`Refunded`, chỉ tăng `IpnProcessedCount`, trả `200 OK` và **không cộng tiền lần 2**.<br>- **E5 — Giả mạo chữ ký / Sai số tiền / Sai OrderId:** Hệ thống từ chối với HTTP `400`/`404`, ghi log cảnh báo và tuyệt đối không cập nhật CSDL. |

---

## 4. Giải thích: Tại sao Ví điện tử MoMo sau khi chỉnh sửa được xem là một Tác nhân độc lập (External Secondary Actor)?

Theo chuẩn UML Use Case (OMG UML 2.5), một **Actor (Tác nhân)** là một thực thể (con người hoặc hệ thống phần mềm khác) nằm **ngoài ranh giới hệ thống (System Boundary)**, tương tác với hệ thống thông qua giao diện trao đổi thông điệp và không chịu sự kiểm soát trực tiếp của hệ thống.

1. **Trước khi chỉnh sửa (chỉ là một phương thức thanh toán nội bộ):**
   - `PaymentController.cs` tự sinh mã `MOMO-...` và tự đặt `Status = "Completed"` ngay trong mã nguồn khách sạn.
   - Không có tiến trình, máy chủ, giao diện hay giao thức truyền thông nào bên ngoài hệ thống khách sạn tham gia xác nhận giao dịch. Do đó, MoMo chỉ là một chuỗi dữ liệu (`PaymentMethod = "Ví điện tử MoMo"`), **không đủ điều kiện là một Actor**.
2. **Sau khi chỉnh sửa (đạt chuẩn External Secondary Actor):**
   - **Tách biệt tiến trình & ranh giới hệ thống:** `MoMoMockGateway` (hoặc MoMo Sandbox) chạy như một dịch vụ web độc lập trên cổng riêng (`localhost:5299`), sở hữu bộ lưu trữ giao dịch, mã `TransId`, và giao diện xác nhận thanh toán riêng.
   - **Giao tiếp qua hợp đồng giao thức chuẩn (HTTP API + HMAC-SHA256):** Hệ thống khách sạn chỉ giao tiếp qua `IPaymentGatewayService` (`create`, `query`, `refund`) và tiếp nhận thông báo bất đồng bộ qua `POST /api/payments/momo/ipn`.
   - **Quyền quyết định độc lập:** Hệ thống khách sạn **không thể tự xác nhận thanh toán thành công**; kết quả giao dịch hoàn toàn phụ thuộc vào phản hồi có chữ ký hợp lệ từ Tác nhân Ví điện tử MoMo.

---

## 5. Hướng dẫn chạy và kiểm thử toàn bộ quy trình trên Localhost

### Bước 1: Cập nhật Cơ sở dữ liệu SQL Server tiếng Việt (không mất dữ liệu cũ)
Mở SQL Server Management Studio (SSMS) hoặc `sqlcmd`:
- Nếu tạo mới CSDL từ đầu: chạy file `/Users/vuongni/Downloads/CongChua_SQLServer_VN.sql` (đã bao gồm sẵn toàn bộ 29 bảng tiếng Việt gồm `ThanhToan` mở rộng và `GiaoDichThanhToan`).
- Nếu CSDL tiếng Việt `CongChua` đã tồn tại trước đó: chạy file migration không làm mất dữ liệu `/Users/vuongni/Downloads/CongChua_SQLServer_VN_MoMo_Migration.sql` (hoặc `Database/CongChua_SQLServer_MoMo_Migration.sql`).

### Bước 2: (Khuyến nghị) Thiết lập khóa bí mật bằng User Secrets thay vì sửa file cấu hình
```bash
cd /Users/vuongni/Downloads/CongChua/CongChua
dotnet user-secrets init
dotnet user-secrets set "MoMo:AccessKey" "SIM_ACCESS_KEY_CONGCHUA_2026"
dotnet user-secrets set "MoMo:SecretKey" "SIM_SECRET_KEY_CONGCHUA_2026_DO_NOT_USE_IN_PROD"
```
*(Trong môi trường Development local, `appsettings.Development.json` đã cấu hình sẵn kết nối tới `http://localhost:5299` để chạy demo ngay).*

### Bước 3: Khởi chạy đồng thời 2 hệ thống độc lập trên 2 cửa sổ Terminal
- **Terminal 1 — Tác nhân Ví điện tử MoMo mô phỏng (`http://localhost:5299`):**
  ```bash
  dotnet run --project /Users/vuongni/Downloads/CongChua/MoMoMockGateway/MoMoMockGateway.csproj
  ```
- **Terminal 2 — Hệ thống Quản lý Khách sạn Công Chúa (`http://localhost:5122`):**
  ```bash
  dotnet run --project /Users/vuongni/Downloads/CongChua/CongChua/CongChua.csproj
  ```

### Bước 4: Kiểm thử thủ công trên trình duyệt
1. Truy cập `http://localhost:5122`, đặt phòng (hoặc đặt bàn tại mục Ẩm thực/Dịch vụ), chọn **Ví điện tử MoMo**, chọn mức **Đặt cọc 30%** hoặc **Thanh toán toàn bộ 100%**, bấm **"Chuyển sang Ví MoMo thanh toán"**.
2. Trình duyệt tự động chuyển sang giao diện Ví MoMo độc lập tại `http://localhost:5299/pay/CC-MOMO-...`.
3. Kiểm thử từng kịch bản ngay trên giao diện Ví MoMo:
   - **Thành công:** Bấm `✓ Xác nhận thanh toán` -> Ví gửi IPN -> quay lại khách sạn thấy trạng thái `Completed`, đơn phòng chuyển `Confirmed`.
   - **Hủy giao dịch:** Bấm `✕ Hủy giao dịch` -> trạng thái `Cancelled`, đơn giữ nguyên `Pending`.
   - **Thất bại:** Bấm `Mô phỏng thanh toán thất bại (Code 1001)` -> trạng thái `Failed`.
   - **Hết hạn:** Bấm `Mô phỏng giao dịch hết hạn (Code 1005)` -> trạng thái `Failed`.
   - **Chống trùng lặp & Chống giả mạo:** Mở lại link giao dịch trên `http://localhost:5299/pay/{orderId}`, bấm các nút `Gửi lại IPN trùng lặp`, `Gửi IPN giả mạo sai số tiền`, `Gửi IPN giả mạo sai chữ ký HMAC` và quan sát bảng **Lịch sử gửi IPN** trả về `HTTP 200` (không cộng tiền lần 2) và `HTTP 400` (từ chối giả mạo).
   - **Mất kết nối Ví:** Tắt Terminal 1 (`MoMoMockGateway`), thử bấm thanh toán MoMo từ khách sạn -> hệ thống báo lỗi mất kết nối, không tự xác nhận thành công.
   - **Tra cứu & Hoàn tiền:** Đăng nhập Admin (`admin@congchuahotel.vn` / `CC-Admin#2026!`) -> vào Chi tiết Hóa đơn hoặc Chi tiết Đơn đặt phòng để bấm **Tra cứu MoMo** hoặc **Hoàn tiền qua MoMo**.

### Bước 5: Chạy bộ kiểm thử tự động (8 kịch bản End-to-End)
```bash
dotnet test /Users/vuongni/Downloads/CongChua/CongChua.slnx --verbosity normal
```
