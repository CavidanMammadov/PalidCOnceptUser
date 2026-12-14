using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.BL.DTOs.TokenDTO;
public class AccessTokenDTO
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiredAt { get; set; }

    public string RefreshToken { get; set; } = string.Empty;
    public DateTime RefreshTokenExpiredAt { get; set; }
}