namespace PalidArt.BL.Services.Abstracts.External;
public interface ISmsService
{
    Task SendSmsAsync(string phoneNumber, string message);
}
