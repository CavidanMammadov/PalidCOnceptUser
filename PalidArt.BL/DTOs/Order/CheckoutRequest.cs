using PalidArt.Core.Enums;

namespace PalidArt.BL.DTOs.Order
{
    public class CheckoutRequest
    {
        public string CustomerName { get; set; } = null!;
        public string CustomerPhone { get; set; } = null!;
        public string? RecipientPhone { get; set; }

        public DeliveryMethod DeliveryMethod { get; set; }
        public string? DeliveryAddress { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string DeliveryInterval { get; set; } = string.Empty;

        public string? CardMessage { get; set; }
        public bool IsAnonymous { get; set; }
        public string? CustomerNotes { get; set; }

        public bool AgreedToTerms { get; set; }

        /// <summary>Sorğunun gəldiyi front ünvanı (Origin). Server tərəfindən doldurulur, müştəridən qəbul edilmir.</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string? FrontOrigin { get; set; }
    }
    public class OrderResponse
    {
        public Guid OrderId { get; set; }
        public decimal ItemsTotal { get; set; }
        public decimal DeliveryFee { get; set; } 
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = null!;
    }
}

