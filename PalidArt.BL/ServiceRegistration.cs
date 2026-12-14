using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PalidArt.BL.Common.Settings;
using PalidArt.BL.Services.Abstracts.External;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.BL.Services.Implements;
using PalidArt.BL.Services.Implements.External;
using PalidArt.BL.Services.Implements.Internal;
using Microsoft.Extensions.Options;
namespace PalidArt.BL;

public static class ServiceRegistration
{
    public static IServiceCollection AddServices(this IServiceCollection services, ConfigurationManager configurations)
    {
        /*services.Configure<KapitalBankOptions>
           (configurations.GetSection("KapitalBank"));*/
        services.AddOptions<KapitalBankOptions>()
    .Bind(configurations.GetSection("KapitalBank"))
    .Validate(o => Uri.TryCreate(o.BaseUrl, UriKind.Absolute, out _),
        "KapitalBank:BaseUrl konfiqurasiyada düzgün mütləq URL kimi təyin edilməlidir.")
    .Validate(o => !string.IsNullOrWhiteSpace(o.Username) && !string.IsNullOrWhiteSpace(o.Password),
        "KapitalBank:Username və Password təyin edilməlidir.")
    .ValidateOnStart();

        services.AddHttpClient<IKapitalPaymentService, KapitalPaymentService>((sp, client) =>
        {
            var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<KapitalBankOptions>>().Value;
            client.BaseAddress = new Uri(opts.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        });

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
        services.AddScoped<ISmsService, SmsService>();
        services.AddScoped<IContactInfoService, ContactInfoService>();
        services.AddScoped<IContactService, ContactService>();
        //services.AddScoped<IKapitalPaymentService, KapitalPaymentService>();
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

