using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities;

public class UserOtp : BaseEntity
{
    public string? Email { get; set; }        // Yalnız Email üçün
    public string? PhoneNumber { get; set; }  // Yalnız SMS üçün
    public string Code { get; set; } = null!; // Hash olunmuş 6 rəqəmli OTP
    public DateTime ExpireAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public int AttemptCount { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}