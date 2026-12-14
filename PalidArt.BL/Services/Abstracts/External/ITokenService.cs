using PalidArt.BL.DTOs.Auth;
using PalidArt.BL.DTOs.TokenDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.BL.Services.Abstracts.External;
public interface ITokenService
{
    AccessTokenDTO CreateToken(List<Claim> claims);
}