using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PalidArt.BL.DTOs.Order;
using PalidArt.BL.Services.Abstracts.Internal;
using System.Security.Claims;

namespace PalidArt.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class OrdersController(IOrderService _service, IConfiguration _configuration) : ControllerBase
    {
        /// <summary>
        /// Kapital Bank ödəniş səhifəsindən qayıdış (hppRedirectUrl). Statusu yoxlayır və istifadəçini
        /// frontend-in uğur/xəta səhifəsinə yönləndirir. Payment:CallbackBaseUrl təyin olunanda aktivdir.
        /// </summary>
        [HttpGet("payment-callback")]
        [AllowAnonymous]
        public async Task<IActionResult> PaymentCallback([FromQuery(Name = "ID")] long id, [FromQuery(Name = "STATUS")] string? status)
        {
            var front = (_configuration["FrontBaseUrl"] ?? "http://localhost:5173").TrimEnd('/');
            const string lang = "az";

            var s = (status ?? "").ToUpperInvariant();
            var reason = s.Contains("CANCEL") ? "cancelled" : s.Contains("DECLIN") || s.Contains("REJECT") ? "declined" : "failed";

            if (id <= 0)
                return Redirect($"{front}/{lang}/payment-failed?reason=invalid");

            try
            {
                var result = await _service.ConfirmPaymentAsync(new ConfirmPaymentDTO { OrderId = id });
                var orderId = result.Data?.OrderId;
                return Redirect($"{front}/{lang}/payment-success" + (orderId is null ? "" : $"?order={orderId}"));
            }
            catch (Exception)
            {
                return Redirect($"{front}/{lang}/payment-failed?reason={reason}");
            }
        }

        // Sorğunun gəldiyi front ünvanı (Origin, yoxdursa Referer)
        private string? GetFrontOrigin()
        {
            var origin = Request.Headers.Origin.ToString();

            if (string.IsNullOrWhiteSpace(origin)
                && Uri.TryCreate(Request.Headers.Referer.ToString(), UriKind.Absolute, out var referer))
            {
                origin = referer.GetLeftPart(UriPartial.Authority);
            }

            return string.IsNullOrWhiteSpace(origin) ? null : origin;
        }

        // Checkout səhifəsində çatdırılma haqqını göstərmək üçün (hesablama ilə eyni mənbə)
        [HttpGet("delivery-fees")]
        [AllowAnonymous]
        public IActionResult GetDeliveryFees() => Ok(_service.GetDeliveryFees());

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            // Checkout yalnız daxil olmuş istifadəçilər üçündür (frontend-də də ProtectedRoute-dur).
            // Qonaq səbəti login zamanı istifadəçi səbətinə köçürülür.
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(new { message = "İstifadəçi identifikasiya olunmadı." });

            try
            {
                request.FrontOrigin = GetFrontOrigin();
                var result = await _service.CheckoutAsync(userId, null, request);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Kapital Bank-dan ödənişdən sonra qayıdanda işləyəcək endpoint
        [HttpPost("confirm-payment")]
        [AllowAnonymous] // Bankdan qayıdanda token olmaya bilər. Status hər halda bankın API-si ilə yoxlanılır.
        public async Task<IActionResult> ConfirmPayment([FromBody] ConfirmPaymentDTO confirmDTO)
        {
            if (confirmDTO is null || confirmDTO.OrderId <= 0)
                return BadRequest(new { message = "Ödəniş ID-si düzgün deyil." });

            try
            {
                var result = await _service.ConfirmPaymentAsync(confirmDTO);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
