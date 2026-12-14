using Microsoft.Extensions.Options;
using PalidArt.BL.Common.Models.PaymentModels.Request;
using PalidArt.BL.Common.Models.PaymentModels.Response;
using PalidArt.BL.Common.Settings;
using PalidArt.BL.DTOs.Payment;
using PalidArt.BL.Services.Abstracts.External;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PalidArt.BL.Services.Implements.External;

public class KapitalPaymentService : IKapitalPaymentService
{
    private readonly HttpClient _httpClient;
    private readonly KapitalBankOptions _options;

    public KapitalPaymentService(HttpClient httpClient, IOptions<KapitalBankOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;

        var credentials =
            Convert.ToBase64String(
                Encoding.ASCII.GetBytes($"{_options.Username}:{_options.Password}")
            );

        
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", credentials);
    }

    public async Task<KapitalCreateOrderResponse> CreateOrderAsync(decimal amount, string description, string redirectUrl)
    {
        var kapitalOrder = new KapitalOrder
        {
            Amount = amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
            Description = description,
            HppRedirectUrl = redirectUrl,
            HppCofCapturePurposes = ["Cit"]
        };

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var payload = new KapitalCreateOrderRequest
        {
            Order = kapitalOrder
        };

        string payloadJson = JsonSerializer.Serialize(payload, options);
        var content = new StringContent(payloadJson, Encoding.UTF8, "application/json"
        );

        var response = await _httpClient.PostAsync("/api/order/", content);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"KapitalBank error ({response.StatusCode}): {responseBody}"
            );
        }

        var deserializeOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        var kapitalCreateOrderResponse = JsonSerializer.Deserialize<KapitalCreateOrderResponse>(responseBody, deserializeOptions);

        if (kapitalCreateOrderResponse?.Order is null || kapitalCreateOrderResponse.Order.Id == 0
            || string.IsNullOrWhiteSpace(kapitalCreateOrderResponse.Order.Password))
            throw new Exception($"KapitalBank cavabı gözlənilən formatda deyil: {responseBody}");

        // Ödəniş linki: bankın qaytardığı hppUrl, yoxdursa konfiqurasiyadakı KapitalBank:HppUrl
        var hppUrl = !string.IsNullOrWhiteSpace(kapitalCreateOrderResponse.Order.HppUrl)
            ? kapitalCreateOrderResponse.Order.HppUrl
            : _options.HppUrl;

        if (string.IsNullOrWhiteSpace(hppUrl))
            throw new Exception("Ödəniş səhifəsinin ünvanı (hppUrl) tapılmadı. KapitalBank:HppUrl konfiqurasiyasını yoxlayın.");

        kapitalCreateOrderResponse.PaymentLink =
            $"{hppUrl}?id={kapitalCreateOrderResponse.Order.Id}&password={Uri.EscapeDataString(kapitalCreateOrderResponse.Order.Password)}";

        return kapitalCreateOrderResponse;
    }


    public async Task<KapitalGetOrderDetailResponse> GetOrderDetailsAsync(long orderId, string password)
    {
        // BaseAddress konfiqurasiyadan gəlir (KapitalBank:BaseUrl) — test/prod yalnız appsettings-də dəyişir
        var url = $"/api/order/{orderId}" +
                  $"?password={Uri.EscapeDataString(password)}&tranDetailLevel=2&tokenDetailLevel=2&orderDetailLevel=2";

        var response = await _httpClient.GetAsync(url);
        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"KapitalBank API error ({response.StatusCode}): {json}");

        var orderDetails = JsonSerializer.Deserialize<KapitalGetOrderDetailResponse>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (orderDetails?.Order is null)
            throw new Exception($"KapitalBank sifariş detalları oxunmadı: {json}");

        return orderDetails;
    }

    public Task<PaymentStatusResultDTO> GetPaymentStatusAsync(KapitalGetOrderDetailResponse orderDetails)
    {
        if (orderDetails?.Order == null)
            throw new ArgumentNullException(nameof(orderDetails));

        var order = orderDetails.Order;

        var successfulTran = order.Trans?.FirstOrDefault(t =>
            t.Type == "Purchase" &&
            t.PmoResultCode == "1" &&
            !string.IsNullOrEmpty(t.ApprovalCode)
        );

        // Qəti göstərici bankın order statusudur (FullyPaid) + təsdiqlənmiş Purchase əməliyyatı.
        // 3DS statusu yalnız məlumat üçündür: frictionless/3DS1 ödənişlərdə "Verified" olmaya bilər.
        var isPaid = string.Equals(order.Status, "FullyPaid", StringComparison.OrdinalIgnoreCase)
                     && successfulTran != null
                     && string.Equals(order.Currency, "AZN", StringComparison.OrdinalIgnoreCase);

        var result = new PaymentStatusResultDTO
        {
            OrderId = order.Id,
            IsPaid = isPaid,
            Amount = order.Amount,
            Currency = order.Currency,
            ApprovalCode = successfulTran?.ApprovalCode,
            Rrn = successfulTran?.Rrn,
            CardBrand = order.SrcToken?.Card?.Brand,
            MaskedPan = order.SrcToken?.DisplayName
        };

        return Task.FromResult(result);
    }
}


