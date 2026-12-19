using Microsoft.AspNetCore.Mvc;
using CongChua.Services.Payment;

namespace CongChua.Controllers
{
    /// <summary>
    /// API Webhook nhận thông báo kết quả thanh toán (IPN - Instant Payment Notification)
    /// từ Tác nhân Ví điện tử MoMo gửi trực tiếp (Server-to-Server) về Hệ thống Khách sạn Công Chúa.
    /// </summary>
    [ApiController]
    [Route("api/payments/momo")]
    public class PaymentCallbackController : ControllerBase
    {
        private readonly PaymentTransactionProcessor _processor;

        public PaymentCallbackController(PaymentTransactionProcessor processor)
        {
            _processor = processor;
        }

        [HttpPost("ipn")]
        public async Task<IActionResult> ReceiveMoMoIpn([FromBody] PaymentCallbackData payload, CancellationToken ct)
        {
            if (payload == null || string.IsNullOrWhiteSpace(payload.OrderId))
            {
                return BadRequest(new { resultCode = 20, message = "Dữ liệu IPN không hợp lệ." });
            }

            var result = await _processor.ProcessCallbackAsync(payload, isIpn: true, ct);

            if (!result.Accepted)
            {
                return StatusCode(result.HttpStatusCode, new
                {
                    resultCode = result.HttpStatusCode,
                    orderId = payload.OrderId,
                    message = result.Message
                });
            }

            return Ok(new
            {
                resultCode = 0,
                orderId = payload.OrderId,
                status = result.Status,
                alreadyProcessed = result.AlreadyProcessed,
                message = result.Message
            });
        }
    }
}
