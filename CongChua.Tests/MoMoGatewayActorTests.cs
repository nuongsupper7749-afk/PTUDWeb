using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using CongChua.Controllers;
using CongChua.Models;
using CongChua.Services.Payment;
using MoMoMockGateway.Services;
using Xunit;

namespace CongChua.Tests
{
    public class MoMoGatewayActorTests : IClassFixture<WebApplicationFactory<MockTransactionStore>>
    {
        private const string PartnerCode = "MOMO_CONGCHUA_SIM";
        private const string AccessKey = "SIM_ACCESS_KEY_CONGCHUA_2026";
        private const string SecretKey = "SIM_SECRET_KEY_CONGCHUA_2026_DO_NOT_USE_IN_PROD";

        private readonly WebApplicationFactory<MockTransactionStore> _gatewayFactory;

        public MoMoGatewayActorTests(WebApplicationFactory<MockTransactionStore> factory)
        {
            _gatewayFactory = factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
                builder.ConfigureAppConfiguration((_, cfg) =>
                {
                    cfg.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["Gateway:PartnerCode"] = PartnerCode,
                        ["Gateway:AccessKey"] = AccessKey,
                        ["Gateway:SecretKey"] = SecretKey,
                        ["Gateway:DefaultExpireMinutes"] = "15"
                    });
                });
            });
        }

        private static CongChuaHotelContext CreateDb(string dbName)
        {
            var opts = new DbContextOptionsBuilder<CongChuaHotelContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new CongChuaHotelContext(opts);
        }

        private MoMoOptions CreateOptions(string endpoint) => new()
        {
            Endpoint = endpoint,
            PartnerCode = PartnerCode,
            AccessKey = AccessKey,
            SecretKey = SecretKey,
            RedirectUrl = "http://localhost:5122/Payment/MoMoReturn",
            IpnUrl = "http://localhost:5122/api/payments/momo/ipn",
            IsSimulation = true,
            TimeoutSeconds = 5,
            ExpireMinutes = 15
        };

        private MoMoPaymentGatewayService CreateGatewayService(HttpClient httpClient, MoMoOptions opts)
            => new(httpClient, Options.Create(opts), NullLogger<MoMoPaymentGatewayService>.Instance);

        private static PaymentCallbackData SignCallback(
            IPaymentGatewayService gw,
            MoMoOptions opts,
            string orderId,
            string requestId,
            long amount,
            int resultCode,
            long transId,
            string message)
        {
            var cb = new PaymentCallbackData
            {
                PartnerCode = opts.PartnerCode,
                OrderId = orderId,
                RequestId = requestId,
                Amount = amount,
                OrderInfo = "Test",
                OrderType = "momo_wallet",
                TransId = transId,
                ResultCode = resultCode,
                Message = message,
                PayType = "qr",
                ResponseTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                ExtraData = string.Empty
            };
            var raw =
                $"accessKey={opts.AccessKey}" +
                $"&amount={cb.Amount}" +
                $"&extraData={cb.ExtraData}" +
                $"&message={cb.Message}" +
                $"&orderId={cb.OrderId}" +
                $"&orderInfo={cb.OrderInfo}" +
                $"&orderType={cb.OrderType}" +
                $"&partnerCode={cb.PartnerCode}" +
                $"&payType={cb.PayType}" +
                $"&requestId={cb.RequestId}" +
                $"&responseTime={cb.ResponseTime}" +
                $"&resultCode={cb.ResultCode}" +
                $"&transId={cb.TransId}";
            cb.Signature = gw.ComputeHmacSha256(raw);
            return cb;
        }

        private static async Task<(Booking booking, Invoice invoice)> SeedBookingAsync(CongChuaHotelContext db, decimal total = 10_000_000m)
        {
            var guest = new Guest { FullName = "Nguyễn Minh Anh", Email = "test@congchua.vn", Phone = "0912345678" };
            db.Guests.Add(guest);
            await db.SaveChangesAsync();

            var booking = new Booking
            {
                BookingCode = $"CC-TEST-{Random.Shared.Next(1000, 9999)}",
                GuestId = guest.GuestId,
                CheckInDate = DateTime.Today.AddDays(1),
                CheckOutDate = DateTime.Today.AddDays(3),
                SubTotal = total / 1.1m,
                TaxAmount = total - (total / 1.1m),
                TotalAmount = total,
                DepositAmount = 0m,
                Status = "Pending",
                PaymentMethod = "Ví điện tử MoMo"
            };
            db.Bookings.Add(booking);
            await db.SaveChangesAsync();

            var invoice = new Invoice
            {
                InvoiceCode = $"HD-TEST-{Random.Shared.Next(1000, 9999)}",
                BookingId = booking.BookingId,
                RoomCharges = booking.SubTotal,
                TaxAmount = booking.TaxAmount,
                TotalAmount = total,
                PaidAmount = 0m,
                Status = "Unpaid"
            };
            db.Invoices.Add(invoice);
            await db.SaveChangesAsync();
            return (booking, invoice);
        }

        private static PaymentController CreatePaymentController(
            CongChuaHotelContext db,
            IPaymentGatewayService gw,
            PaymentTransactionProcessor processor)
        {
            var controller = new PaymentController(db, gw, processor);
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Scheme = "http";
            httpContext.Request.Host = new HostString("localhost:5122");
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, new SimpleTempDataProvider());
            return controller;
        }

        // =====================================================================
        // TC1: Thanh toán thành công (Booking đặt cọc 30% + Service toàn bộ 100%)
        // =====================================================================
        [Fact]
        public async Task TC1_BookingDeposit_And_ServiceFull_PaymentSuccess_UpdatesDbOnlyAfterValidIpn()
        {
            using var db = CreateDb(nameof(TC1_BookingDeposit_And_ServiceFull_PaymentSuccess_UpdatesDbOnlyAfterValidIpn));
            var (booking, invoice) = await SeedBookingAsync(db, 10_000_000m);

            using var gatewayClient = _gatewayFactory.CreateClient();
            var opts = CreateOptions(gatewayClient.BaseAddress!.ToString().TrimEnd('/'));
            var gw = CreateGatewayService(gatewayClient, opts);
            var processor = new PaymentTransactionProcessor(db, gw, NullLogger<PaymentTransactionProcessor>.Instance);
            var controller = CreatePaymentController(db, gw, processor);

            // 1) Hệ thống khách sạn gửi yêu cầu tạo giao dịch sang Ví MoMo (đặt cọc 30% = 3.000.000)
            var actionResult = await controller.Process("booking", booking.BookingCode, null, "MoMo", "deposit", null, null);
            var redirect = Assert.IsType<RedirectResult>(actionResult);
            Assert.Contains("/pay/CC-MOMO-", redirect.Url);

            // Kiểm tra: Hệ thống khách sạn KHÔNG tự xác nhận thành công trước khi có IPN!
            var tx = await db.PaymentTransactions.SingleAsync();
            Assert.Equal(PaymentStatuses.Pending, tx.Status);
            Assert.Equal(3_000_000m, tx.Amount);
            Assert.Equal(0m, (await db.Invoices.FindAsync(invoice.InvoiceId))!.PaidAmount);
            Assert.Equal("Pending", (await db.Bookings.FindAsync(booking.BookingId))!.Status);

            // 2) Ví điện tử MoMo gửi IPN hợp lệ (ResultCode = 0)
            var ipn = SignCallback(gw, opts, tx.OrderId, tx.RequestId, 3_000_000, 0, 4026120001, "Giao dịch thành công.");
            var ipnController = new PaymentCallbackController(processor);
            var ipnResp = await ipnController.ReceiveMoMoIpn(ipn, CancellationToken.None);
            Assert.IsType<OkObjectResult>(ipnResp);

            // 3) Kiểm tra CSDL đã cập nhật đúng
            var updatedTx = await db.PaymentTransactions.SingleAsync();
            var updatedInv = await db.Invoices.FindAsync(invoice.InvoiceId);
            var updatedBooking = await db.Bookings.FindAsync(booking.BookingId);
            Assert.Equal(PaymentStatuses.Completed, updatedTx.Status);
            Assert.Equal("4026120001", updatedTx.GatewayTransId);
            Assert.Equal(3_000_000m, updatedInv!.PaidAmount);
            Assert.Equal("Partial", updatedInv.Status);
            Assert.Equal("Confirmed", updatedBooking!.Status);
            Assert.Equal(3_000_000m, updatedBooking.DepositAmount);

            // 4) Kiểm tra luôn thanh toán dịch vụ (Service - thanh toán toàn bộ 100%)
            var srvOrder = new RestaurantOrder
            {
                VenueName = "L'Orangerie All-Day Dining",
                GuestName = "Nguyễn Minh Anh",
                Phone = "0912345678",
                GuestsCount = 2,
                TotalAmount = 2_500_000m,
                Status = "Chờ đặt cọc"
            };
            db.RestaurantOrders.Add(srvOrder);
            await db.SaveChangesAsync();

            var srvAction = await controller.Process("service", null, srvOrder.RestaurantOrderId, "MoMo", "full", null, null);
            Assert.IsType<RedirectResult>(srvAction);

            var srvTx = await db.PaymentTransactions.SingleAsync(t => t.TargetType == "Service");
            Assert.Equal(PaymentStatuses.Pending, srvTx.Status);
            Assert.Equal("Chờ đặt cọc", (await db.RestaurantOrders.FindAsync(srvOrder.RestaurantOrderId))!.Status);

            var srvIpn = SignCallback(gw, opts, srvTx.OrderId, srvTx.RequestId, 2_500_000, 0, 4026120002, "Giao dịch thành công.");
            var srvRes = await processor.ProcessCallbackAsync(srvIpn, isIpn: true);
            Assert.True(srvRes.Accepted);
            Assert.Equal(PaymentStatuses.Completed, srvRes.Status);
            Assert.Equal("Đã thanh toán", (await db.RestaurantOrders.FindAsync(srvOrder.RestaurantOrderId))!.Status);
        }

        // =====================================================================
        // TC2: Thanh toán thất bại (ResultCode = 1001)
        // =====================================================================
        [Fact]
        public async Task TC2_PaymentFailed_MarksFailedAndDoesNotConfirmBooking()
        {
            using var db = CreateDb(nameof(TC2_PaymentFailed_MarksFailedAndDoesNotConfirmBooking));
            var (booking, invoice) = await SeedBookingAsync(db, 8_000_000m);

            using var gatewayClient = _gatewayFactory.CreateClient();
            var opts = CreateOptions(gatewayClient.BaseAddress!.ToString().TrimEnd('/'));
            var gw = CreateGatewayService(gatewayClient, opts);
            var processor = new PaymentTransactionProcessor(db, gw, NullLogger<PaymentTransactionProcessor>.Instance);
            var controller = CreatePaymentController(db, gw, processor);

            await controller.Process("booking", booking.BookingCode, null, "MoMo", "full", null, null);
            var tx = await db.PaymentTransactions.SingleAsync();

            var failIpn = SignCallback(gw, opts, tx.OrderId, tx.RequestId, 8_000_000, 1001, 4026120003, "Không đủ số dư.");
            var res = await processor.ProcessCallbackAsync(failIpn, isIpn: true);

            Assert.True(res.Accepted);
            Assert.Equal(PaymentStatuses.Failed, res.Status);
            Assert.Equal(0m, (await db.Invoices.FindAsync(invoice.InvoiceId))!.PaidAmount);
            Assert.Equal("Pending", (await db.Bookings.FindAsync(booking.BookingId))!.Status);
        }

        // =====================================================================
        // TC3: Khách hàng hủy thanh toán (ResultCode = 1006)
        // =====================================================================
        [Fact]
        public async Task TC3_CustomerCancelled_MarksCancelledAndKeepsBookingPending()
        {
            using var db = CreateDb(nameof(TC3_CustomerCancelled_MarksCancelledAndKeepsBookingPending));
            var (booking, invoice) = await SeedBookingAsync(db, 6_000_000m);

            using var gatewayClient = _gatewayFactory.CreateClient();
            var opts = CreateOptions(gatewayClient.BaseAddress!.ToString().TrimEnd('/'));
            var gw = CreateGatewayService(gatewayClient, opts);
            var processor = new PaymentTransactionProcessor(db, gw, NullLogger<PaymentTransactionProcessor>.Instance);
            var controller = CreatePaymentController(db, gw, processor);

            await controller.Process("booking", booking.BookingCode, null, "MoMo", "deposit", null, null);
            var tx = await db.PaymentTransactions.SingleAsync();

            var cancelIpn = SignCallback(gw, opts, tx.OrderId, tx.RequestId, 1_800_000, 1006, 4026120004, "Người dùng hủy giao dịch.");
            var res = await processor.ProcessCallbackAsync(cancelIpn, isIpn: true);

            Assert.True(res.Accepted);
            Assert.Equal(PaymentStatuses.Cancelled, res.Status);
            Assert.Equal(0m, (await db.Invoices.FindAsync(invoice.InvoiceId))!.PaidAmount);
            Assert.Equal("Pending", (await db.Bookings.FindAsync(booking.BookingId))!.Status);
        }

        // =====================================================================
        // TC4: Giao dịch hết hạn (ResultCode = 1005)
        // =====================================================================
        [Fact]
        public async Task TC4_TransactionExpired_MarksFailedWithCode1005()
        {
            using var db = CreateDb(nameof(TC4_TransactionExpired_MarksFailedWithCode1005));
            var (booking, invoice) = await SeedBookingAsync(db, 5_000_000m);

            using var gatewayClient = _gatewayFactory.CreateClient();
            var opts = CreateOptions(gatewayClient.BaseAddress!.ToString().TrimEnd('/'));
            var gw = CreateGatewayService(gatewayClient, opts);
            var processor = new PaymentTransactionProcessor(db, gw, NullLogger<PaymentTransactionProcessor>.Instance);
            var controller = CreatePaymentController(db, gw, processor);

            await controller.Process("booking", booking.BookingCode, null, "MoMo", "deposit", null, null);
            var tx = await db.PaymentTransactions.SingleAsync();

            var expIpn = SignCallback(gw, opts, tx.OrderId, tx.RequestId, 1_500_000, 1005, 4026120005, "Giao dịch đã hết hạn.");
            var res = await processor.ProcessCallbackAsync(expIpn, isIpn: true);

            Assert.True(res.Accepted);
            Assert.Equal(PaymentStatuses.Failed, res.Status);
            Assert.Equal(1005, (await db.PaymentTransactions.SingleAsync()).ResultCode);
            Assert.Equal(0m, (await db.Invoices.FindAsync(invoice.InvoiceId))!.PaidAmount);
        }

        // =====================================================================
        // TC5: Ví điện tử gửi kết quả IPN nhiều lần (Chống xử lý trùng lặp - Idempotency)
        // =====================================================================
        [Fact]
        public async Task TC5_DuplicateIpn_OnlyCreditsInvoiceOnce()
        {
            using var db = CreateDb(nameof(TC5_DuplicateIpn_OnlyCreditsInvoiceOnce));
            var (booking, invoice) = await SeedBookingAsync(db, 10_000_000m);

            using var gatewayClient = _gatewayFactory.CreateClient();
            var opts = CreateOptions(gatewayClient.BaseAddress!.ToString().TrimEnd('/'));
            var gw = CreateGatewayService(gatewayClient, opts);
            var processor = new PaymentTransactionProcessor(db, gw, NullLogger<PaymentTransactionProcessor>.Instance);
            var controller = CreatePaymentController(db, gw, processor);

            await controller.Process("booking", booking.BookingCode, null, "MoMo", "deposit", null, null);
            var tx = await db.PaymentTransactions.SingleAsync();
            var ipn = SignCallback(gw, opts, tx.OrderId, tx.RequestId, 3_000_000, 0, 4026120006, "Thành công.");

            var r1 = await processor.ProcessCallbackAsync(ipn, isIpn: true);
            var r2 = await processor.ProcessCallbackAsync(ipn, isIpn: true);
            var r3 = await processor.ProcessCallbackAsync(ipn, isIpn: true);

            Assert.True(r1.Accepted && !r1.AlreadyProcessed);
            Assert.True(r2.Accepted && r2.AlreadyProcessed);
            Assert.True(r3.Accepted && r3.AlreadyProcessed);

            var updatedInv = await db.Invoices.FindAsync(invoice.InvoiceId);
            var updatedTx = await db.PaymentTransactions.SingleAsync();
            Assert.Equal(3_000_000m, updatedInv!.PaidAmount); // Chỉ cộng đúng 1 lần!
            Assert.Equal(3, updatedTx.IpnProcessedCount);
        }

        // =====================================================================
        // TC6: Sai số tiền, sai mã giao dịch, hoặc giả mạo chữ ký
        // =====================================================================
        [Fact]
        public async Task TC6_TamperedAmount_UnknownOrder_Or_InvalidSignature_AreRejected()
        {
            using var db = CreateDb(nameof(TC6_TamperedAmount_UnknownOrder_Or_InvalidSignature_AreRejected));
            var (booking, invoice) = await SeedBookingAsync(db, 10_000_000m);

            using var gatewayClient = _gatewayFactory.CreateClient();
            var opts = CreateOptions(gatewayClient.BaseAddress!.ToString().TrimEnd('/'));
            var gw = CreateGatewayService(gatewayClient, opts);
            var processor = new PaymentTransactionProcessor(db, gw, NullLogger<PaymentTransactionProcessor>.Instance);
            var controller = CreatePaymentController(db, gw, processor);

            await controller.Process("booking", booking.BookingCode, null, "MoMo", "deposit", null, null);
            var tx = await db.PaymentTransactions.SingleAsync();

            // 6a. Sai chữ ký HMAC
            var badSigIpn = SignCallback(gw, opts, tx.OrderId, tx.RequestId, 3_000_000, 0, 4026120007, "Thành công.");
            badSigIpn.Signature = "fake_signature_123456";
            var resBadSig = await processor.ProcessCallbackAsync(badSigIpn, isIpn: true);
            Assert.False(resBadSig.Accepted);
            Assert.Equal(400, resBadSig.HttpStatusCode);

            // 6b. Sai số tiền (chữ ký đúng nhưng số tiền bị sửa từ 3.000.000 thành 100.000)
            var wrongAmtIpn = SignCallback(gw, opts, tx.OrderId, tx.RequestId, 100_000, 0, 4026120007, "Thành công.");
            var resWrongAmt = await processor.ProcessCallbackAsync(wrongAmtIpn, isIpn: true);
            Assert.False(resWrongAmt.Accepted);
            Assert.Equal(400, resWrongAmt.HttpStatusCode);

            // 6c. Sai mã đơn hàng (OrderId không tồn tại)
            var unknownOrderIpn = SignCallback(gw, opts, "CC-MOMO-NOT-EXIST", "REQ-999", 3_000_000, 0, 4026120008, "Thành công.");
            var resUnknown = await processor.ProcessCallbackAsync(unknownOrderIpn, isIpn: true);
            Assert.False(resUnknown.Accepted);
            Assert.Equal(404, resUnknown.HttpStatusCode);

            // Đảm bảo CSDL vẫn an toàn, chưa bị cập nhật thành công
            Assert.Equal(PaymentStatuses.Pending, (await db.PaymentTransactions.SingleAsync()).Status);
            Assert.Equal(0m, (await db.Invoices.FindAsync(invoice.InvoiceId))!.PaidAmount);
        }

        // =====================================================================
        // TC7: Mất kết nối với Ví điện tử MoMo
        // =====================================================================
        [Fact]
        public async Task TC7_GatewayUnreachable_MarksFailedAndDoesNotSelfConfirm()
        {
            using var db = CreateDb(nameof(TC7_GatewayUnreachable_MarksFailedAndDoesNotSelfConfirm));
            var (booking, invoice) = await SeedBookingAsync(db, 10_000_000m);

            using var brokenClient = new HttpClient();
            var opts = CreateOptions("http://127.0.0.1:59999"); // Cổng không tồn tại
            var gw = CreateGatewayService(brokenClient, opts);
            var processor = new PaymentTransactionProcessor(db, gw, NullLogger<PaymentTransactionProcessor>.Instance);
            var controller = CreatePaymentController(db, gw, processor);

            var result = await controller.Process("booking", booking.BookingCode, null, "MoMo", "deposit", null, null);
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Checkout", redirect.ActionName);
            Assert.NotNull(controller.TempData["Error"]);

            var tx = await db.PaymentTransactions.SingleAsync();
            Assert.Equal(PaymentStatuses.Failed, tx.Status);
            Assert.Equal(-503, tx.ResultCode);
            Assert.Equal(0m, (await db.Invoices.FindAsync(invoice.InvoiceId))!.PaidAmount);
            Assert.Equal("Pending", (await db.Bookings.FindAsync(booking.BookingId))!.Status);
        }

        // =====================================================================
        // TC8: Tra cứu trạng thái (Query) & Hoàn tiền (Refund) với MoMoMockGateway
        // =====================================================================
        [Fact]
        public async Task TC8_QueryStatus_And_RefundViaGateway_WorkEndToEnd()
        {
            using var db = CreateDb(nameof(TC8_QueryStatus_And_RefundViaGateway_WorkEndToEnd));
            var (booking, invoice) = await SeedBookingAsync(db, 10_000_000m);

            using var gatewayClient = _gatewayFactory.CreateClient();
            var opts = CreateOptions(gatewayClient.BaseAddress!.ToString().TrimEnd('/'));
            var gw = CreateGatewayService(gatewayClient, opts);
            var processor = new PaymentTransactionProcessor(db, gw, NullLogger<PaymentTransactionProcessor>.Instance);
            var controller = CreatePaymentController(db, gw, processor);

            // 1. Tạo giao dịch trên MoMoMockGateway
            await controller.Process("booking", booking.BookingCode, null, "MoMo", "deposit", null, null);
            var tx = await db.PaymentTransactions.SingleAsync();

            // 2. Tra cứu khi đang Pending -> vẫn Pending (resultCode = 1000)
            var q1 = await processor.SyncStatusFromGatewayAsync(tx.OrderId);
            Assert.True(q1.Accepted);
            Assert.Equal(PaymentStatuses.Pending, q1.Status);

            // 3. Khách hàng bấm "Xác nhận thanh toán" trên giao diện Ví MoMoMockGateway
            var store = (MockTransactionStore)_gatewayFactory.Services.GetService(typeof(MockTransactionStore))!;
            var mockTx = store.GetByOrderId(tx.OrderId)!;
            mockTx.TransId = store.NextTransId();
            store.RegisterTransId(mockTx);
            mockTx.Status = "Completed";
            mockTx.ResultCode = 0;
            mockTx.Message = "Giao dịch thành công.";

            // 4. Tra cứu lại từ Hệ thống Khách sạn -> tự động đồng bộ sang Completed
            var q2 = await processor.SyncStatusFromGatewayAsync(tx.OrderId);
            Assert.True(q2.Accepted);
            Assert.Equal(PaymentStatuses.Completed, q2.Status);
            Assert.Equal(3_000_000m, (await db.Invoices.FindAsync(invoice.InvoiceId))!.PaidAmount);

            // 5. Hủy đặt phòng -> Gửi yêu cầu hoàn tiền sang Ví MoMo
            var (refundOk, refundMsg) = await processor.RefundTransactionAsync(tx.PaymentTransactionId, "Khách hủy phòng trước 48h");
            Assert.True(refundOk, refundMsg);

            var refundedTx = await db.PaymentTransactions.SingleAsync();
            var refundedInv = await db.Invoices.FindAsync(invoice.InvoiceId);
            Assert.Equal(PaymentStatuses.Refunded, refundedTx.Status);
            Assert.Equal(3_000_000m, refundedTx.RefundAmount);
            Assert.False(string.IsNullOrWhiteSpace(refundedTx.RefundTransId));
            Assert.Equal(0m, refundedInv!.PaidAmount);
            Assert.Equal(PaymentStatuses.Refunded, refundedInv.Status);
        }

        // =====================================================================
        // TC9: Kiểm tra ánh xạ EF Core sang toàn bộ bảng & cột tiếng Việt (CongChua_SQLServer_VN.sql)
        // =====================================================================
        [Fact]
        public void TC9_VietnameseDatabaseSchemaMapping_MatchesSqlServerVnScript()
        {
            var opts = new DbContextOptionsBuilder<CongChuaHotelContext>()
                .UseSqlServer("Server=localhost;Database=CongChua;Trusted_Connection=True;")
                .Options;
            using var db = new CongChuaHotelContext(opts);
            var model = db.Model;

            var expectedTables = new Dictionary<Type, string>
            {
                [typeof(Building)] = "ToaNha",
                [typeof(Floor)] = "Tang",
                [typeof(RoomType)] = "LoaiPhong",
                [typeof(Room)] = "Phong",
                [typeof(Guest)] = "KhachHang",
                [typeof(Booking)] = "DatPhong",
                [typeof(BookingRoom)] = "ChiTietDatPhong",
                [typeof(BookingRoomNight)] = "DemDatPhong",
                [typeof(Service)] = "DichVu",
                [typeof(Invoice)] = "HoaDon",
                [typeof(Payment)] = "ThanhToan",
                [typeof(PaymentTransaction)] = "GiaoDichThanhToan",
                [typeof(Department)] = "PhongBan",
                [typeof(Employee)] = "NhanVien",
                [typeof(Supplier)] = "NhaCungCap",
                [typeof(Inventory)] = "KhoVatTu",
                [typeof(User)] = "NguoiDung",
                [typeof(Role)] = "VaiTro",
                [typeof(Permission)] = "Quyen",
                [typeof(UserRole)] = "NguoiDungVaiTro",
                [typeof(RolePermission)] = "VaiTroQuyen",
                [typeof(ContactMessage)] = "TinNhanLienHe",
                [typeof(Review)] = "DanhGia",
                [typeof(MaintenanceRequest)] = "YeuCauBaoTri",
                [typeof(HousekeepingTask)] = "CongViecBuongPhong",
                [typeof(RestaurantOrder)] = "DonNhaHang",
                [typeof(HotelSetting)] = "CaiDatKhachSan",
                [typeof(NewsPost)] = "TinTuc",
                [typeof(Offer)] = "UuDai"
            };

            foreach (var (clrType, expectedTable) in expectedTables)
            {
                var entityType = model.FindEntityType(clrType);
                Assert.NotNull(entityType);
                Assert.Equal(expectedTable, entityType!.GetTableName());
            }

            // Kiểm tra các cột quan trọng của ThanhToan & GiaoDichThanhToan
            var payEntity = model.FindEntityType(typeof(Payment))!;
            Assert.Equal("MaThanhToan", payEntity.FindProperty(nameof(Payment.PaymentId))!.GetColumnName());
            Assert.Equal("MaHoaDon", payEntity.FindProperty(nameof(Payment.InvoiceId))!.GetColumnName());
            Assert.Equal("MaDonNgoai", payEntity.FindProperty(nameof(Payment.ExternalOrderId))!.GetColumnName());

            var txEntity = model.FindEntityType(typeof(PaymentTransaction))!;
            Assert.Equal("MaGiaoDichTT", txEntity.FindProperty(nameof(PaymentTransaction.PaymentTransactionId))!.GetColumnName());
            Assert.Equal("MaDonGiaoDich", txEntity.FindProperty(nameof(PaymentTransaction.OrderId))!.GetColumnName());
            Assert.Equal("SoLanNhanIPN", txEntity.FindProperty(nameof(PaymentTransaction.IpnProcessedCount))!.GetColumnName());
        }

        private sealed class SimpleTempDataProvider : ITempDataProvider
        {
            private readonly Dictionary<string, object> _data = new();
            public IDictionary<string, object> LoadTempData(HttpContext context) => _data;
            public void SaveTempData(HttpContext context, IDictionary<string, object> values)
            {
                _data.Clear();
                foreach (var kv in values) _data[kv.Key] = kv.Value;
            }
        }
    }
}
