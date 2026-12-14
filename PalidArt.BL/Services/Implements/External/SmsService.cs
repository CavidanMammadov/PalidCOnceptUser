using Microsoft.Extensions.Configuration;
using PalidArt.BL.Exceptions.Common;
using PalidArt.BL.Services.Abstracts.External;
using PalidArt.Core.Entities.Identity;

namespace PalidArt.BL.Services.Implements.External;

public class SmsService : ISmsService
{

    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly SmsOptions _smsSettings;

    public SmsService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _smsSettings = _configuration.GetSection("SmsOptions").Get<SmsOptions>() ?? new();
    }


    public async Task SendSmsAsync(string phoneNumber, string message)
    {
        string url =
    $"https://gw.soft-line.az/sendsms?user={_smsSettings.User}" +
    $"&password={_smsSettings.Password}" +
    $"&gsm={phoneNumber}" +
    $"&from={_smsSettings.From}" +
    $"&text={Uri.EscapeDataString(message)}";

        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            throw new SmsSendingFailedException();
        }
    }
}