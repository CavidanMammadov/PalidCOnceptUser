using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.BL.DTOs.Payment;
public class PaymentStatusResultDTO
{
    public long OrderId { get; set; }
    public bool IsPaid { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; }
    public string? ApprovalCode { get; set; }
    public string? Rrn { get; set; }
    public string? CardBrand { get; set; }
    public string? MaskedPan { get; set; }
}
