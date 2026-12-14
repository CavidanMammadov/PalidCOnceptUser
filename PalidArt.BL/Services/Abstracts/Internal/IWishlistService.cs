using Microsoft.AspNetCore.Http.HttpResults;
using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs;

namespace PalidArt.BL.Services.Abstracts.Internal;

public interface IWishlistService
{
    Task<Response<WishlistGetDTO>> GetWishlistAsync(CancellationToken cancellationToken = default);
    Task<Response<NoContent>> ToggleProductInWishlistAsync(Guid productId);
}