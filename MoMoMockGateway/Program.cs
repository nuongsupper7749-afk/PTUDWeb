using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using MoMoMockGateway.Models;
using MoMoMockGateway.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<GatewayOptions>(builder.Configuration.GetSection("Gateway"));
builder.Services.AddSingleton<MockTransactionStore>();
builder.Services.AddHttpClient("ipn-client", client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

static string FormatVnd(long amount) => string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0:N0} ₫", amount);

static string HtmlEncode(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);

static MoMoIpnPayload BuildIpnPayload(MockWalletTransaction tx, GatewayOptions opt, long? overrideAmount = null, string? overrideSignature = null)
{
    var payload = new MoMoIpnPayload
    {
        PartnerCode = tx.PartnerCode,
        OrderId = tx.OrderId,
        RequestId = tx.RequestId,
        Amount = overrideAmount ?? tx.Amount,
        OrderInfo = tx.OrderInfo,
        OrderType = "momo_wallet",
        TransId = tx.TransId,
        ResultCode = tx.ResultCode,
        Message = tx.Message,
        PayType = "qr",
        ResponseTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
        ExtraData = tx.ExtraData
    };
    var raw = MoMoSignatureHelper.BuildIpnRawSignature(opt.AccessKey, payload);
    payload.Signature = overrideSignature ?? MoMoSignatureHelper.ComputeHmacSha256(raw, opt.SecretKey);
    return payload;
}

static async Task<IpnDeliveryLog> SendIpnAsync(
    IHttpClientFactory httpClientFactory,
    MockWalletTransaction tx,
    MoMoIpnPayload payload,
    string note)
{
    var log = new IpnDeliveryLog
    {
        SentAt = DateTime.Now,
        TargetUrl = tx.IpnUrl,
        Note = note
    };

    if (string.IsNullOrWhiteSpace(tx.IpnUrl))
    {
        log.ResponseSnippet = "Không có ipnUrl để gửi callback.";
        return log;
    }

    try
    {
        var client = httpClientFactory.CreateClient("ipn-client");
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var resp = await client.PostAsync(tx.IpnUrl, content);
        log.HttpStatus = (int)resp.StatusCode;
        var body = await resp.Content.ReadAsStringAsync();
        log.ResponseSnippet = body.Length > 300 ? body[..300] + "..." : body;
    }
    catch (Exception ex)
    {
        log.HttpStatus = 0;
        log.ResponseSnippet = $"Lỗi gửi IPN: {ex.Message}";
    }

    lock (tx)
    {
        tx.IpnLogs.Insert(0, log);
    }
    return log;
}

static string BuildRedirectUrl(MockWalletTransaction tx, MoMoIpnPayload payload)
{
    var sep = tx.RedirectUrl.Contains('?') ? "&" : "?";
    var qs = string.Join("&", new[]
    {
        $"partnerCode={Uri.EscapeDataString(payload.PartnerCode)}",
        $"orderId={Uri.EscapeDataString(payload.OrderId)}",
        $"requestId={Uri.EscapeDataString(payload.RequestId)}",
        $"amount={payload.Amount}",
        $"orderInfo={Uri.EscapeDataString(payload.OrderInfo)}",
        $"orderType={Uri.EscapeDataString(payload.OrderType)}",
        $"transId={payload.TransId}",
        $"resultCode={payload.ResultCode}",
        $"message={Uri.EscapeDataString(payload.Message)}",
        $"payType={Uri.EscapeDataString(payload.PayType)}",
        $"responseTime={payload.ResponseTime}",
        $"extraData={Uri.EscapeDataString(payload.ExtraData)}",
        $"signature={Uri.EscapeDataString(payload.Signature)}"
    });
    return tx.RedirectUrl + sep + qs;
}

// =====================================================================
// 1. API TẠO GIAO DỊCH (Chuẩn MoMo v2: POST /v2/gateway/api/create)
// =====================================================================
app.MapPost("/v2/gateway/api/create", (
    MoMoCreateRequest req,
    HttpContext ctx,
    MockTransactionStore store,
    IOptions<GatewayOptions> options) =>
{
    var opt = options.Value;
    if (string.IsNullOrWhiteSpace(opt.AccessKey) || string.IsNullOrWhiteSpace(opt.SecretKey))
    {
        return Results.Json(new
        {
            partnerCode = req.PartnerCode,
            orderId = req.OrderId,
            requestId = req.RequestId,
            resultCode = 99,
            message = "Cổng Ví MoMo mô phỏng chưa được cấu hình AccessKey/SecretKey."
        }, statusCode: 500);
    }

    if (!string.Equals(req.PartnerCode, opt.PartnerCode, StringComparison.Ordinal))
    {
        return Results.Json(new
        {
            partnerCode = req.PartnerCode,
            orderId = req.OrderId,
            requestId = req.RequestId,
            resultCode = 20,
            message = "PartnerCode không hợp lệ."
        }, statusCode: 400);
    }

    var rawSig = MoMoSignatureHelper.BuildCreateRawSignature(opt.AccessKey, req);
    var expectedSig = MoMoSignatureHelper.ComputeHmacSha256(rawSig, opt.SecretKey);
    if (!MoMoSignatureHelper.FixedTimeEquals(req.Signature, expectedSig))
    {
        return Results.Json(new
        {
            partnerCode = req.PartnerCode,
            orderId = req.OrderId,
            requestId = req.RequestId,
            resultCode = 13,
            message = "Xác thực chữ ký giao dịch (HMAC-SHA256) thất bại."
        }, statusCode: 400);
    }

    if (req.Amount < 1000)
    {
        return Results.Json(new
        {
            partnerCode = req.PartnerCode,
            orderId = req.OrderId,
            requestId = req.RequestId,
            resultCode = 21,
            message = "Số tiền giao dịch không hợp lệ (tối thiểu 1.000 VNĐ)."
        }, statusCode: 400);
    }

    var expireMinutes = req.ExpireMinutes.HasValue && req.ExpireMinutes.Value > 0
        ? req.ExpireMinutes.Value
        : opt.DefaultExpireMinutes;

    var tx = new MockWalletTransaction
    {
        OrderId = req.OrderId,
        RequestId = req.RequestId,
        PartnerCode = req.PartnerCode,
        PartnerName = string.IsNullOrWhiteSpace(req.PartnerName) ? "Khách sạn Công Chúa 5★" : req.PartnerName,
        Amount = req.Amount,
        OrderInfo = req.OrderInfo,
        RedirectUrl = req.RedirectUrl,
        IpnUrl = req.IpnUrl,
        ExtraData = req.ExtraData ?? string.Empty,
        RequestType = req.RequestType,
        Status = "Pending",
        ResultCode = 1000,
        Message = "Giao dịch đã được khởi tạo, đang chờ khách hàng xác nhận.",
        CreatedAt = DateTime.Now,
        ExpiresAt = DateTime.Now.AddMinutes(expireMinutes)
    };

    if (!store.TryAdd(tx))
    {
        return Results.Json(new
        {
            partnerCode = req.PartnerCode,
            orderId = req.OrderId,
            requestId = req.RequestId,
            resultCode = 41,
            message = "OrderId đã tồn tại trên hệ thống Ví MoMo."
        }, statusCode: 409);
    }

    var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
    var payUrl = $"{baseUrl}/pay/{Uri.EscapeDataString(tx.OrderId)}";

    return Results.Json(new
    {
        partnerCode = tx.PartnerCode,
        orderId = tx.OrderId,
        requestId = tx.RequestId,
        amount = tx.Amount,
        responseTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
        message = "Thành công.",
        resultCode = 0,
        payUrl,
        qrCodeUrl = $"momo://mock-pay?orderId={tx.OrderId}&amount={tx.Amount}",
        deeplink = $"momo://mock-pay?orderId={tx.OrderId}"
    });
});

// =====================================================================
// 2. API TRA CỨU TRẠNG THÁI GIAO DỊCH (POST /v2/gateway/api/query)
// =====================================================================
app.MapPost("/v2/gateway/api/query", (
    MoMoQueryRequest req,
    MockTransactionStore store,
    IOptions<GatewayOptions> options) =>
{
    var opt = options.Value;
    var rawSig = MoMoSignatureHelper.BuildQueryRawSignature(opt.AccessKey, req);
    var expectedSig = MoMoSignatureHelper.ComputeHmacSha256(rawSig, opt.SecretKey);
    if (!MoMoSignatureHelper.FixedTimeEquals(req.Signature, expectedSig))
    {
        return Results.Json(new
        {
            partnerCode = req.PartnerCode,
            orderId = req.OrderId,
            requestId = req.RequestId,
            resultCode = 13,
            message = "Chữ ký tra cứu không hợp lệ."
        }, statusCode: 400);
    }

    var tx = store.GetByOrderId(req.OrderId);
    if (tx == null)
    {
        return Results.Json(new
        {
            partnerCode = req.PartnerCode,
            orderId = req.OrderId,
            requestId = req.RequestId,
            resultCode = 1004,
            message = "Không tìm thấy giao dịch trên Ví MoMo."
        }, statusCode: 404);
    }

    return Results.Json(new
    {
        partnerCode = tx.PartnerCode,
        orderId = tx.OrderId,
        requestId = req.RequestId,
        extraData = tx.ExtraData,
        amount = tx.Amount,
        transId = tx.TransId,
        payType = "qr",
        resultCode = tx.ResultCode,
        refundTrans = tx.LastRefundTransId.HasValue
            ? new[] { new { orderId = tx.OrderId, amount = tx.RefundedAmount, resultCode = 0, transId = tx.LastRefundTransId.Value } }
            : Array.Empty<object>(),
        message = tx.Message,
        responseTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
    });
});

// =====================================================================
// 3. API HOÀN TIỀN GIAO DỊCH (POST /v2/gateway/api/refund)
// =====================================================================
app.MapPost("/v2/gateway/api/refund", (
    MoMoRefundRequest req,
    MockTransactionStore store,
    IOptions<GatewayOptions> options) =>
{
    var opt = options.Value;
    var rawSig = MoMoSignatureHelper.BuildRefundRawSignature(opt.AccessKey, req);
    var expectedSig = MoMoSignatureHelper.ComputeHmacSha256(rawSig, opt.SecretKey);
    if (!MoMoSignatureHelper.FixedTimeEquals(req.Signature, expectedSig))
    {
        return Results.Json(new
        {
            partnerCode = req.PartnerCode,
            orderId = req.OrderId,
            requestId = req.RequestId,
            resultCode = 13,
            message = "Chữ ký hoàn tiền không hợp lệ."
        }, statusCode: 400);
    }

    var tx = store.GetByTransId(req.TransId);
    if (tx == null)
    {
        return Results.Json(new
        {
            partnerCode = req.PartnerCode,
            orderId = req.OrderId,
            requestId = req.RequestId,
            resultCode = 1004,
            message = "Không tìm thấy giao dịch gốc (TransId) để hoàn tiền."
        }, statusCode: 404);
    }

    lock (tx)
    {
        if (tx.ResultCode != 0 && tx.Status != "Completed")
        {
            return Results.Json(new
            {
                partnerCode = req.PartnerCode,
                orderId = req.OrderId,
                requestId = req.RequestId,
                resultCode = 1080,
                message = "Giao dịch gốc chưa thành công hoặc đã hoàn tiền toàn bộ."
            }, statusCode: 400);
        }

        var availableToRefund = tx.Amount - tx.RefundedAmount;
        if (req.Amount <= 0 || req.Amount > availableToRefund)
        {
            return Results.Json(new
            {
                partnerCode = req.PartnerCode,
                orderId = req.OrderId,
                requestId = req.RequestId,
                resultCode = 1081,
                message = $"Số tiền hoàn ({req.Amount}) vượt quá số tiền có thể hoàn ({availableToRefund})."
            }, statusCode: 400);
        }

        var refundTransId = store.NextTransId();
        tx.RefundedAmount += req.Amount;
        tx.LastRefundTransId = refundTransId;
        tx.RefundReason = req.Description;
        tx.UpdatedAt = DateTime.Now;
        if (tx.RefundedAmount >= tx.Amount)
        {
            tx.Status = "Refunded";
            tx.Message = "Giao dịch đã được hoàn tiền thành công qua Ví MoMo.";
        }

        return Results.Json(new
        {
            partnerCode = tx.PartnerCode,
            orderId = req.OrderId,
            requestId = req.RequestId,
            amount = req.Amount,
            transId = refundTransId,
            resultCode = 0,
            message = "Hoàn tiền thành công.",
            responseTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        });
    }
});

// =====================================================================
// 4. GIAO DIỆN XÁC NHẬN THANH TOÁN ĐỘC LẬP CỦA VÍ ĐIỆN TỬ MOMO
// =====================================================================
app.MapGet("/pay/{orderId}", (string orderId, MockTransactionStore store, IOptions<GatewayOptions> options) =>
{
    var opt = options.Value;
    var tx = store.GetByOrderId(orderId);
    if (tx == null)
    {
        return Results.Content("<html><body style='font-family:sans-serif;padding:40px'><h2>Không tìm thấy phiên giao dịch trên Ví MoMo</h2><p>Mã đơn hàng không tồn tại.</p><a href='/'>Về trang quản trị Ví MoMo Mô phỏng</a></body></html>", "text/html; charset=utf-8", statusCode: 404);
    }

    var remainingSec = Math.Max(0, (int)(tx.ExpiresAt - DateTime.Now).TotalSeconds);
    var isPending = tx.Status == "Pending" && remainingSec > 0;
    var statusColor = tx.Status switch
    {
        "Completed" => "#059669",
        "Refunded" => "#4f46e5",
        "Cancelled" => "#d97706",
        "Failed" or "Expired" => "#dc2626",
        _ => "#a50064"
    };

    var ipnHistoryHtml = new StringBuilder();
    foreach (var log in tx.IpnLogs)
    {
        ipnHistoryHtml.Append($"<div style='padding:8px;border:1px solid #f3d1e4;border-radius:6px;margin-bottom:6px;font-size:12px;background:#fff'><strong>{log.SentAt:HH:mm:ss}</strong> • HTTP <code>{log.HttpStatus}</code> • {HtmlEncode(log.Note)}<div style='color:#6b7280;margin-top:4px;word-break:break-all'>{HtmlEncode(log.ResponseSnippet)}</div></div>");
    }

    var html = $@"<!DOCTYPE html>
<html lang='vi'>
<head>
<meta charset='utf-8' />
<meta name='viewport' content='width=device-width,initial-scale=1' />
<title>Ví điện tử MoMo (Mô phỏng) — Xác nhận thanh toán</title>
<style>
  body {{ margin:0; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; background:#fdf2f8; color:#1f2937; }}
  .banner {{ background:#7c2d12; color:#fef3c7; padding:10px 16px; text-align:center; font-size:13px; font-weight:600; letter-spacing:.2px; }}
  .topbar {{ background:#a50064; color:#fff; padding:16px 24px; display:flex; justify-content:space-between; align-items:center; }}
  .brand {{ font-size:20px; font-weight:800; display:flex; align-items:center; gap:10px; }}
  .logo {{ width:36px; height:36px; border-radius:8px; background:#fff; color:#a50064; display:flex; align-items:center; justify-content:center; font-weight:900; }}
  .wrap {{ max-width:960px; margin:28px auto; padding:0 16px; display:grid; grid-template-columns:1.1fr .9fr; gap:24px; }}
  @media (max-width:768px) {{ .wrap {{ grid-template-columns:1fr; }} }}
  .card {{ background:#fff; border:1px solid #f3d1e4; border-radius:12px; padding:24px; box-shadow:0 4px 20px rgba(165,0,100,.06); }}
  .row {{ display:flex; justify-content:space-between; padding:10px 0; border-bottom:1px solid #f3f4f6; font-size:14px; gap:12px; }}
  .amount {{ font-size:28px; font-weight:800; color:#a50064; font-family:ui-monospace,monospace; }}
  .badge {{ display:inline-block; padding:4px 10px; border-radius:999px; font-size:12px; font-weight:700; color:#fff; background:{statusColor}; }}
  .btn {{ width:100%; padding:13px 16px; border:none; border-radius:8px; font-size:15px; font-weight:700; cursor:pointer; margin-top:10px; transition:.15s; }}
  .btn-ok {{ background:#a50064; color:#fff; }} .btn-ok:hover {{ background:#880052; }}
  .btn-cancel {{ background:#fff; color:#374151; border:1px solid #d1d5db; }} .btn-cancel:hover {{ background:#f9fafb; }}
  .btn-fail {{ background:#fee2e2; color:#b91c1c; border:1px solid #fecaca; }} .btn-fail:hover {{ background:#fecaca; }}
  .btn-exp {{ background:#fef3c7; color:#92400e; border:1px solid #fde68a; }} .btn-exp:hover {{ background:#fde68a; }}
  .btn-sm {{ padding:8px 12px; font-size:12px; margin-top:6px; }}
  .qr-box {{ border:2px dashed #f0abcf; border-radius:12px; padding:18px; text-align:center; background:#fff9fc; margin-bottom:16px; }}
  .input {{ width:100%; box-sizing:border-box; padding:10px 12px; border:1px solid #d1d5db; border-radius:8px; font-family:ui-monospace,monospace; margin-top:6px; }}
  .test-box {{ margin-top:18px; padding-top:16px; border-top:1px dashed #e5e7eb; }}
</style>
</head>
<body>
  <div class='banner'>⚠️ {HtmlEncode(opt.EnvironmentBanner)}</div>
  <div class='topbar'>
    <div class='brand'><div class='logo'>MoMo</div><span>Cổng Thanh Toán Ví Điện Tử MoMo (External Actor)</span></div>
    <a href='/' style='color:#fce7f3;font-size:13px;text-decoration:none'>Bảng điều khiển Ví →</a>
  </div>
  <div class='wrap'>
    <div class='card'>
      <div style='display:flex;justify-content:space-between;align-items:center;margin-bottom:14px'>
        <h2 style='margin:0;color:#a50064'>Thông tin đơn thanh toán</h2>
        <span class='badge'>{HtmlEncode(tx.Status)}</span>
      </div>
      <div class='row'><span>Đơn vị thụ hưởng</span><strong>{HtmlEncode(tx.PartnerName)}</strong></div>
      <div class='row'><span>Mã đơn hàng (OrderId)</span><code style='font-weight:700'>{HtmlEncode(tx.OrderId)}</code></div>
      <div class='row'><span>Nội dung thanh toán</span><strong>{HtmlEncode(tx.OrderInfo)}</strong></div>
      <div class='row'><span>Mã giao dịch MoMo (TransId)</span><code>{(tx.TransId > 0 ? tx.TransId.ToString() : "Chưa cấp (chờ xác nhận)")}</code></div>
      <div class='row'><span>Thời gian hết hạn</span><strong id='cd' style='font-family:monospace;color:#b45309'>{remainingSec / 60:D2}:{remainingSec % 60:D2}</strong></div>
      <div style='margin-top:16px;padding:14px;background:#fdf2f8;border-radius:8px;display:flex;justify-content:space-between;align-items:center'>
        <span style='font-weight:600'>Số tiền thanh toán</span>
        <span class='amount'>{FormatVnd(tx.Amount)}</span>
      </div>
      <p style='font-size:12px;color:#6b7280;margin-top:14px;line-height:1.5'>
        Đây là giao diện độc lập của <strong>Tác nhân Ví điện tử MoMo</strong> chạy trên cổng riêng (<code>localhost:5299</code>).
        Khi bạn xác nhận hoặc hủy, Ví MoMo sẽ gửi <strong>IPN Callback (Server-to-Server)</strong> kèm chữ ký HMAC-SHA256 về Hệ thống Khách sạn Công Chúa, sau đó chuyển hướng bạn quay lại website khách sạn.
      </p>
      {(tx.IpnLogs.Count > 0 ? "<div style='margin-top:16px'><strong style='font-size:13px'>Lịch sử gửi IPN Callback về Khách sạn:</strong><div style='margin-top:8px'>" + ipnHistoryHtml + "</div></div>" : "")}
    </div>

    <div class='card'>
      <div class='qr-box'>
        <div style='font-size:12px;color:#a50064;font-weight:700;margin-bottom:8px'>QUÉT MÃ QR BẰNG ỨNG DỤNG MOMO (MÔ PHỎNG)</div>
        <svg width='150' height='150' viewBox='0 0 150 150' style='background:#fff;padding:8px;border:1px solid #f3d1e4;border-radius:8px'>
          <rect x='10' y='10' width='36' height='36' fill='#a50064'/><rect x='16' y='16' width='24' height='24' fill='#fff'/><rect x='22' y='22' width='12' height='12' fill='#a50064'/>
          <rect x='104' y='10' width='36' height='36' fill='#a50064'/><rect x='110' y='16' width='24' height='24' fill='#fff'/><rect x='116' y='22' width='12' height='12' fill='#a50064'/>
          <rect x='10' y='104' width='36' height='36' fill='#a50064'/><rect x='16' y='110' width='24' height='24' fill='#fff'/><rect x='22' y='116' width='12' height='12' fill='#a50064'/>
          <rect x='58' y='18' width='10' height='10' fill='#111'/><rect x='76' y='18' width='10' height='10' fill='#111'/>
          <rect x='58' y='40' width='12' height='12' fill='#111'/><rect x='78' y='44' width='14' height='10' fill='#111'/>
          <rect x='18' y='60' width='12' height='12' fill='#111'/><rect x='38' y='64' width='10' height='18' fill='#111'/>
          <rect x='60' y='60' width='30' height='30' rx='6' fill='#a50064'/><text x='75' y='79' text-anchor='middle' fill='#fff' font-size='10' font-weight='bold'>MoMo</text>
          <rect x='102' y='60' width='14' height='12' fill='#111'/><rect x='122' y='68' width='14' height='14' fill='#111'/>
          <rect x='60' y='102' width='14' height='14' fill='#111'/><rect x='84' y='106' width='12' height='24' fill='#111'/>
          <rect x='106' y='108' width='28' height='12' fill='#111'/><rect x='114' y='126' width='20' height='12' fill='#111'/>
        </svg>
        <div style='font-size:12px;color:#6b7280;margin-top:6px'>Ví nguồn: <strong>0912 345 678</strong> • Số dư khả dụng: <strong>99.000.000 ₫ (Mô phỏng)</strong></div>
      </div>

      {(isPending ? $@"
      <form method='post' action='/pay/{Uri.EscapeDataString(tx.OrderId)}/action'>
        <label style='font-size:13px;font-weight:600;display:block'>Mã PIN xác thực Ví MoMo (mặc định 123456):</label>
        <input class='input' type='password' name='pin' value='123456' maxlength='6' />
        <button class='btn btn-ok' type='submit' name='action' value='approve'>✓ Xác nhận thanh toán {FormatVnd(tx.Amount)}</button>
        <button class='btn btn-cancel' type='submit' name='action' value='cancel'>✕ Hủy giao dịch &amp; quay về khách sạn</button>
        <div class='test-box'>
          <div style='font-size:12px;font-weight:700;color:#6b7280;margin-bottom:6px'>CÔNG CỤ KIỂM THỬ ĐỒ ÁN (MÔ PHỎNG LỖI):</div>
          <button class='btn btn-fail btn-sm' type='submit' name='action' value='fail'>Mô phỏng thanh toán thất bại (Số dư không đủ — Code 1001)</button>
          <button class='btn btn-exp btn-sm' type='submit' name='action' value='expire'>Mô phỏng giao dịch hết hạn (Code 1005)</button>
        </div>
      </form>" : $@"
      <div style='padding:14px;background:#f9fafb;border-radius:8px;border:1px solid #e5e7eb;font-size:14px'>
        <strong>Trạng thái cuối:</strong> {HtmlEncode(tx.Status)} (ResultCode: <code>{tx.ResultCode}</code>)<br/>
        <span style='color:#4b5563'>{HtmlEncode(tx.Message)}</span>
      </div>
      <div class='test-box'>
        <div style='font-size:12px;font-weight:700;color:#6b7280;margin-bottom:6px'>KIỂM THỬ BẢO MẬT &amp; CHỐNG TRÙNG LẶP (IPN):</div>
        <form method='post' action='/pay/{Uri.EscapeDataString(tx.OrderId)}/simulate-ipn'>
          <button class='btn btn-cancel btn-sm' type='submit' name='mode' value='duplicate'>Gửi lại IPN trùng lặp (Test Idempotency)</button>
          <button class='btn btn-fail btn-sm' type='submit' name='mode' value='wrong_amount'>Gửi IPN giả mạo sai số tiền</button>
          <button class='btn btn-fail btn-sm' type='submit' name='mode' value='wrong_signature'>Gửi IPN giả mạo sai chữ ký HMAC</button>
        </form>
      </div>")}
    </div>
  </div>
  <script>
    let s = {remainingSec};
    setInterval(() => {{
      if (s > 0) s--;
      const el = document.getElementById('cd');
      if (el) el.innerText = String(Math.floor(s/60)).padStart(2,'0') + ':' + String(s%60).padStart(2,'0');
    }}, 1000);
  </script>
</body>
</html>";

    return Results.Content(html, "text/html; charset=utf-8");
});

// =====================================================================
// 5. XỬ LÝ HÀNH ĐỘNG CỦA KHÁCH HÀNG TRÊN VÍ MOMO + GỬI IPN + REDIRECT
// =====================================================================
app.MapPost("/pay/{orderId}/action", async (
    string orderId,
    HttpRequest request,
    MockTransactionStore store,
    IHttpClientFactory httpClientFactory,
    IOptions<GatewayOptions> options) =>
{
    var opt = options.Value;
    var tx = store.GetByOrderId(orderId);
    if (tx == null) return Results.NotFound("Không tìm thấy giao dịch.");

    var form = await request.ReadFormAsync();
    var action = form["action"].ToString();

    lock (tx)
    {
        if (tx.Status == "Pending")
        {
            tx.TransId = store.NextTransId();
            store.RegisterTransId(tx);
            tx.UpdatedAt = DateTime.Now;

            switch (action)
            {
                case "approve":
                    tx.Status = "Completed";
                    tx.ResultCode = 0;
                    tx.Message = "Giao dịch thành công.";
                    break;
                case "cancel":
                    tx.Status = "Cancelled";
                    tx.ResultCode = 1006;
                    tx.Message = "Giao dịch bị từ chối bởi người dùng trên Ví MoMo.";
                    break;
                case "expire":
                    tx.Status = "Expired";
                    tx.ResultCode = 1005;
                    tx.Message = "Giao dịch đã hết hạn thanh toán.";
                    break;
                default:
                    tx.Status = "Failed";
                    tx.ResultCode = 1001;
                    tx.Message = "Thanh toán thất bại do tài khoản Ví MoMo không đủ số dư.";
                    break;
            }
        }
    }

    var ipnPayload = BuildIpnPayload(tx, opt);
    await SendIpnAsync(httpClientFactory, tx, ipnPayload, $"IPN kết quả ({tx.Status}, ResultCode={tx.ResultCode})");

    var redirectUrl = BuildRedirectUrl(tx, ipnPayload);
    return Results.Redirect(redirectUrl);
});

// =====================================================================
// 6. CÔNG CỤ KIỂM THỬ GỬI LẠI IPN / GIẢ MẠO IPN
// =====================================================================
app.MapPost("/pay/{orderId}/simulate-ipn", async (
    string orderId,
    HttpRequest request,
    MockTransactionStore store,
    IHttpClientFactory httpClientFactory,
    IOptions<GatewayOptions> options) =>
{
    var opt = options.Value;
    var tx = store.GetByOrderId(orderId);
    if (tx == null) return Results.NotFound("Không tìm thấy giao dịch.");

    var form = await request.ReadFormAsync();
    var mode = form["mode"].ToString();

    MoMoIpnPayload payload;
    string note;
    if (mode == "wrong_amount")
    {
        payload = BuildIpnPayload(tx, opt, overrideAmount: tx.Amount + 50000);
        note = "Test IPN sai số tiền (+50.000 ₫)";
    }
    else if (mode == "wrong_signature")
    {
        payload = BuildIpnPayload(tx, opt, overrideSignature: "00000000000000000000000000000000invalid");
        note = "Test IPN giả mạo chữ ký";
    }
    else
    {
        payload = BuildIpnPayload(tx, opt);
        note = "Test gửi lại IPN trùng lặp (Idempotency)";
    }

    await SendIpnAsync(httpClientFactory, tx, payload, note);
    return Results.Redirect($"/pay/{Uri.EscapeDataString(tx.OrderId)}");
});

// =====================================================================
// 7. TRANG TỔNG QUAN DỊCH VỤ VÍ ĐIỆN TỬ MOMO MÔ PHỎNG
// =====================================================================
app.MapGet("/", (MockTransactionStore store, IOptions<GatewayOptions> options) =>
{
    var opt = options.Value;
    var list = store.GetAll();
    var rows = new StringBuilder();
    foreach (var tx in list)
    {
        rows.Append($@"<tr>
            <td><a href='/pay/{Uri.EscapeDataString(tx.OrderId)}' style='color:#a50064;font-weight:700'>{HtmlEncode(tx.OrderId)}</a></td>
            <td><code>{(tx.TransId > 0 ? tx.TransId.ToString() : "—")}</code></td>
            <td>{HtmlEncode(tx.OrderInfo)}</td>
            <td style='font-family:monospace;font-weight:700'>{FormatVnd(tx.Amount)}</td>
            <td><strong>{HtmlEncode(tx.Status)}</strong> ({tx.ResultCode})</td>
            <td>{tx.IpnLogs.Count} lần</td>
            <td>{tx.CreatedAt:dd/MM/yyyy HH:mm:ss}</td>
        </tr>");
    }

    var html = $@"<!DOCTYPE html>
<html lang='vi'>
<head>
<meta charset='utf-8' />
<title>MoMo Mock Payment Gateway — External Actor</title>
<style>
  body {{ margin:0; font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,sans-serif; background:#fdf2f8; color:#1f2937; }}
  .banner {{ background:#7c2d12; color:#fef3c7; padding:10px 16px; text-align:center; font-size:13px; font-weight:600; }}
  .topbar {{ background:#a50064; color:#fff; padding:18px 28px; font-size:20px; font-weight:800; }}
  .wrap {{ max-width:1100px; margin:28px auto; padding:0 16px; }}
  .card {{ background:#fff; border:1px solid #f3d1e4; border-radius:12px; padding:24px; }}
  table {{ width:100%; border-collapse:collapse; font-size:14px; margin-top:16px; }}
  th, td {{ padding:10px 12px; border-bottom:1px solid #f3f4f6; text-align:left; }}
  th {{ background:#fdf2f8; color:#a50064; }}
</style>
</head>
<body>
  <div class='banner'>⚠️ {HtmlEncode(opt.EnvironmentBanner)}</div>
  <div class='topbar'>Ví điện tử MoMo Mô phỏng (Mock Payment Gateway — localhost:5299)</div>
  <div class='wrap'>
    <div class='card'>
      <h2 style='margin-top:0;color:#a50064'>Danh sách giao dịch tiếp nhận từ Đối tác ({list.Count})</h2>
      <p style='font-size:13px;color:#4b5563'>
        API Endpoints đang hoạt động:
        <code>POST /v2/gateway/api/create</code> •
        <code>POST /v2/gateway/api/query</code> •
        <code>POST /v2/gateway/api/refund</code> •
        <code>GET /pay/{{orderId}}</code>
      </p>
      <table>
        <thead>
          <tr><th>OrderId</th><th>MoMo TransId</th><th>Nội dung</th><th>Số tiền</th><th>Trạng thái</th><th>IPN đã gửi</th><th>Thời gian</th></tr>
        </thead>
        <tbody>
          {(list.Count == 0 ? "<tr><td colspan='7' style='text-align:center;color:#6b7280;padding:24px'>Chưa có giao dịch nào. Hãy đặt phòng hoặc đặt dịch vụ tại Khách sạn Công Chúa và chọn thanh toán Ví MoMo.</td></tr>" : rows.ToString())}
        </tbody>
      </table>
    </div>
  </div>
</body>
</html>";

    return Results.Content(html, "text/html; charset=utf-8");
});

app.Run();

public partial class Program { }
