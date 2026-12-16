using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PalidArt.BL.Services.Abstracts.External;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.BL.Services.Implements;
using PalidArt.BL.Services.Implements.External;
using PalidArt.BL.Services.Implements.Internal;
namespace PalidArt.BL;

public static class ServiceRegistration
{
    public static IServiceCollection AddServices(this IServiceCollection services, ConfigurationManager configurations)
    {
        services.AddHttpContextAccessor();
        services.AddHttpClient();
        #region Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, JWTService>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IBasketService, BasketService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ISliderService, SliderService>();
        services.AddScoped<ITeamMemberService, TeamMemberService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderNotificationService, OrderNotificationService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<IBlogService, BlogService>();
        services.AddScoped<ITestimonialService, TestimonialService>();
        // SmsService konstruktorda HttpClient istəyir
        services.AddHttpClient<ISmsService, SmsService>();
        services.AddScoped<IContactInfoService, ContactInfoService>();
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<IRoomService, RoomService>();
        return services;
        #endregion
    }

    public static IServiceCollection AddFluentValidation(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssembly(typeof(ServiceRegistration).Assembly);
        return services;
    }
}

