namespace PalidArt.API.Common.Helpers;

public static class EmailBodyMaker
{
    public static (string BodyHTML, string BodyPlainText) GetNewOrderMailBody(
        string orderNumber, string customerName, string customerPhone, string? recipientPhone,
        string deliveryMethod, string? deliveryAddress, DateTime deliveryTime, string deliveryInterval,
        string? cardMessage, bool isAnonymous, string? customerNotes,
        decimal itemsTotal, decimal deliveryFee, decimal totalAmount,
        IEnumerable<(string Name, string? Size, int Quantity, decimal UnitPrice)> items,
        string? failureReason = null)
    {
        var failed = failureReason is not null;
        static string E(string? s) => System.Net.WebUtility.HtmlEncode(s ?? "-");
        var deliveryLabel = deliveryMethod switch
        {
            "PickupFromStore" => "Mağazadan götürmə",
            "FixedZoneCourier" => "Kuryer (sabit zona)",
            "ManagerAssignedCourier" => "Kuryer (menecer təyinatlı)",
            _ => deliveryMethod
        };

        var rows = string.Join("", items.Select(i =>
            $"<tr><td style=\"padding:8px 12px;border-bottom:1px solid #edf2f7\">{E(i.Name)}{(string.IsNullOrWhiteSpace(i.Size) ? "" : " (" + E(i.Size) + ")")}</td>" +
            $"<td style=\"padding:8px 12px;border-bottom:1px solid #edf2f7;text-align:center\">{i.Quantity}</td>" +
            $"<td style=\"padding:8px 12px;border-bottom:1px solid #edf2f7;text-align:right\">{i.UnitPrice:0.00} AZN</td></tr>"));

        string row(string l, string v) =>
            $"<tr><td style=\"padding:10px 16px;border-bottom:1px solid #edf2f7;font-weight:600;background:#f8fafc;width:35%\">{l}</td><td style=\"padding:10px 16px;border-bottom:1px solid #edf2f7\">{v}</td></tr>";

        string html = $@"<!DOCTYPE html>
<html lang=""az""><head><meta charset=""UTF-8""></head>
<body style=""font-family:'Segoe UI',Tahoma,sans-serif;background:#f4f6f9;margin:0;padding:20px;color:#333"">
<div style=""max-width:640px;margin:0 auto;background:#fff;border:1px solid #e1e6eb;border-radius:8px;overflow:hidden"">
  <div style=""background:{(failed ? "#b91c1c" : "#be185d")};color:#fff;padding:22px;text-align:center""><h2 style=""margin:0;font-size:20px"">{(failed ? "Ödəniş Uğursuz – Sifariş" : "Yeni Sifariş")} #{E(orderNumber)}</h2></div>
  <div style=""padding:24px"">
    <p style=""font-size:15px;line-height:1.5"">Hörmətli SMM,<br>{(failed ? "Aşağıdakı sifarişin <strong>ödənişi uğursuz oldu</strong> və sifariş təsdiqlənmədi." : "Saytdan yeni <strong>ödənilmiş sifariş</strong> daxil olub.")}</p>
    <table style=""width:100%;border-collapse:collapse;font-size:14px;margin-bottom:20px"">
      {(failed ? row("Uğursuzluq səbəbi", "<strong style=\"color:#b91c1c\">" + E(failureReason) + "</strong>") : "")}
      {row("Müştəri", E(customerName))}
      {row("Telefon", E(customerPhone))}
      {row("Alıcının telefonu", E(recipientPhone))}
      {row("Çatdırılma", E(deliveryLabel))}
      {row("Ünvan", E(deliveryAddress))}
      {row("Tarix / vaxt", E(deliveryTime.ToString("dd.MM.yyyy")) + " " + E(deliveryInterval))}
      {row("Kart mesajı", E(cardMessage))}
      {row("Anonim", isAnonymous ? "Bəli" : "Xeyr")}
      {row("Müştəri qeydi", E(customerNotes))}
    </table>
    <table style=""width:100%;border-collapse:collapse;font-size:14px"">
      <tr style=""background:#f8fafc""><th style=""padding:8px 12px;text-align:left"">Məhsul</th><th style=""padding:8px 12px"">Say</th><th style=""padding:8px 12px;text-align:right"">Qiymət</th></tr>
      {rows}
    </table>
    <p style=""text-align:right;font-size:14px;line-height:1.7"">Məhsullar: {itemsTotal:0.00} AZN<br>Çatdırılma: {deliveryFee:0.00} AZN<br><strong style=""font-size:16px"">Cəmi: {totalAmount:0.00} AZN</strong></p>
  </div>
  <div style=""background:#f8fafc;padding:14px;text-align:center;font-size:12px;color:#718096;border-top:1px solid #edf2f7"">Bu məktub <strong>PalidArtFlowers System</strong> tərəfindən avtomatik göndərilib.</div>
</div></body></html>";

        string plain = $"{(failed ? "Ödəniş uğursuz" : "Yeni sifariş")} #{orderNumber}{(failed ? " (" + failureReason + ")" : "")}\nMüştəri: {customerName} ({customerPhone})\nÇatdırılma: {deliveryLabel}, {deliveryAddress}\nCəmi: {totalAmount:0.00} AZN";
        return (html, plain);
    }

    public static (string BodyHTML, string BodyPlainText) GetGeneralApplicationMailBody(string fullName, string email, string phone, string positionName)
    {
        string html = $@"
        <!DOCTYPE html>
        <html lang=""az"">
        <head>
            <meta charset=""UTF-8"">
            <style>
                body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f4f6f9; margin: 0; padding: 20px; color: #333; }}
                .container {{ max-width: 600px; background: #ffffff; margin: 0 auto; border-radius: 8px; box-shadow: 0 4px 10px rgba(0,0,0,0.05); overflow: hidden; border: 1px solid #e1e6eb; }}
                .header {{ background-color: #1a365d; color: #ffffff; padding: 24px; text-align: center; }}
                .header h2 {{ margin: 0; font-size: 20px; font-weight: 600; letter-spacing: 0.5px; }}
                .content {{ padding: 28px; }}
                .intro {{ font-size: 15px; color: #555; margin-bottom: 20px; line-height: 1.5; }}
                .info-table {{ width: 100%; border-collapse: collapse; margin-bottom: 24px; }}
                .info-table td {{ padding: 12px 16px; border-bottom: 1px solid #edf2f7; font-size: 14px; }}
                .info-table td.label {{ font-weight: 600; color: #4a5568; width: 35%; background-color: #f8fafc; }}
                .info-table td.value {{ color: #1a202c; }}
                .footer {{ background-color: #f8fafc; padding: 16px; text-align: center; font-size: 12px; color: #718096; border-top: 1px solid #edf2f7; }}
                .badge {{ display: inline-block; padding: 4px 8px; background-color: #ebf8ff; color: #2b6cb0; border-radius: 4px; font-weight: 600; font-size: 13px; }}
            </style>
        </head>
        <body>
            <div class=""container"">
                <div class=""header"">
                    <h2>Müraciət Bildirişi</h2>
                </div>
                <div class=""content"">
                    <p class=""intro"">Hörmətli İnsan Resursları komandası,<br>Veb-sayt üzərindən yeni <strong>Ümumi Müraciət</strong> daxil olmuşdur. Namizəd haqqında məlumatlar aşağıda qeyd edilmişdir:</p>
                    
                    <table class=""info-table"">
                        <tr>
                            <td class=""label"">Müraciət Tipi</td>
                            <td class=""value""><span class=""badge"">Ümumi Müraciət</span></td>
                        </tr>
                        <tr>
                            <td class=""label"">Maraqlandığı Vəzifə</td>
                            <td class=""value""><strong>{positionName}</strong></td>
                        </tr>
                        <tr>
                            <td class=""label"">Ad və Soyad</td>
                            <td class=""value"">{fullName}</td>
                        </tr>
                        <tr>
                            <td class=""label"">E-poçt Ünvanı</td>
                            <td class=""value""><a href=""mailto:{email}"" style=""color: #2b6cb0; text-decoration: none;"">{email}</a></td>
                        </tr>
                        <tr>
                            <td class=""label"">Əlaqə Nömrəsi</td>
                            <td class=""value"">{phone}</td>
                        </tr>
                    </table>
                </div>
                <div class=""footer"">
                    <p style=""margin: 0;"">Bu məktub <strong>PalidArtFlowers System</strong> tərəfindən avtomatik generasiya olunmuşdur.</p>
                </div>
            </div>
        </body>
        </html>";

        string plain = $@"HÖRMƏTLİ İNSAN RESURSLARI KOMANDASI,

Veb-sayt üzərindən yeni Ümumi Müraciət daxil olmuşdur.

NAMİZƏD MƏLUMATLARI:
-------------------------------------------
Müraciət Tipi      : Ümumi Müraciət
Maraqlandığı Vəzifə: {positionName}
Ad və Soyad        : {fullName}
E-poçt Ünvanı      : {email}
Əlaqə Nömrəsi      : {phone}
-------------------------------------------

PalidArtFlowers Otomasyon Sistemi";

        return (html, plain);
    }

    public static (string BodyHTML, string BodyPlainText) GetJobApplicationMailBody(string fullName, string email, string phone, string vacancyTitle)
    {
        string html = $@"
        <!DOCTYPE html>
        <html lang=""az"">
        <head>
            <meta charset=""UTF-8"">
            <style>
                body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f4f6f9; margin: 0; padding: 20px; color: #333; }}
                .container {{ max-width: 600px; background: #ffffff; margin: 0 auto; border-radius: 8px; box-shadow: 0 4px 10px rgba(0,0,0,0.05); overflow: hidden; border: 1px solid #e1e6eb; }}
                .header {{ background-color: #0d9488; color: #ffffff; padding: 24px; text-align: center; }}
                .header h2 {{ margin: 0; font-size: 20px; font-weight: 600; letter-spacing: 0.5px; }}
                .content {{ padding: 28px; }}
                .intro {{ font-size: 15px; color: #555; margin-bottom: 20px; line-height: 1.5; }}
                .info-table {{ width: 100%; border-collapse: collapse; margin-bottom: 24px; }}
                .info-table td {{ padding: 12px 16px; border-bottom: 1px solid #edf2f7; font-size: 14px; }}
                .info-table td.label {{ font-weight: 600; color: #4a5568; width: 35%; background-color: #f8fafc; }}
                .info-table td.value {{ color: #1a202c; }}
                .footer {{ background-color: #f8fafc; padding: 16px; text-align: center; font-size: 12px; color: #718096; border-top: 1px solid #edf2f7; }}
                .badge {{ display: inline-block; padding: 4px 8px; background-color: #ccfbf1; color: #0f766e; border-radius: 4px; font-weight: 600; font-size: 13px; }}
            </style>
        </head>
        <body>
            <div class=""container"">
                <div class=""header"">
                    <h2>Vakansiya Müraciəti Bildirişi</h2>
                </div>
                <div class=""content"">
                    <p class=""intro"">Hörmətli İnsan Resursları komandası,<br>Aktiv vakansiyanıza yeni <strong>İş Müraciəti</strong> daxil olmuşdur. Namizəd haqqında məlumatlar aşağıda qeyd edilmişdir:</p>
                    
                    <table class=""info-table"">
                        <tr>
                            <td class=""label"">Müraciət Tipi</td>
                            <td class=""value""><span class=""badge"">Vakansiya Müraciəti</span></td>
                        </tr>
                        <tr>
                            <td class=""label"">Vakansiya</td>
                            <td class=""value""><strong>{vacancyTitle}</strong></td>
                        </tr>
                        <tr>
                            <td class=""label"">Ad və Soyad</td>
                            <td class=""value"">{fullName}</td>
                        </tr>
                        <tr>
                            <td class=""label"">E-poçt Ünvanı</td>
                            <td class=""value""><a href=""mailto:{email}"" style=""color: #0d9488; text-decoration: none;"">{email}</a></td>
                        </tr>
                        <tr>
                            <td class=""label"">Əlaqə Nömrəsi</td>
                            <td class=""value"">{phone}</td>
                        </tr>
                    </table>
                </div>
                <div class=""footer"">
                    <p style=""margin: 0;"">Bu məktub <strong>PalidArtFlowers System</strong> tərəfindən avtomatik generasiya olunmuşdur.</p>
                </div>
            </div>
        </body>
        </html>";

        string plain = $@"HÖRMƏTLİ İNSAN RESURSLARI KOMANDASI,

Aktiv vakansiyanıza yeni İş Müraciəti daxil olmuşdur.

NAMİZƏD MƏLUMATLARI:
-------------------------------------------
Müraciət Tipi: Vakansiya Müraciəti
Vakansiya    : {vacancyTitle}
Ad və Soyad  : {fullName}
E-poçt Ünvanı: {email}
Əlaqə Nömrəsi: {phone}
-------------------------------------------

PalidArtFlowers Otomasyon Sistemi";

        return (html, plain);
    }

    public static (string BodyHTML, string BodyPlainText) GetContactMailBody(string fullName, string email, string phone, string message)
    {
        string html = $@"
        <!DOCTYPE html>
        <html lang=""az"">
        <head>
            <meta charset=""UTF-8"">
            <style>
                body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f4f6f9; margin: 0; padding: 20px; color: #333; }}
                .container {{ max-width: 600px; background: #ffffff; margin: 0 auto; border-radius: 8px; box-shadow: 0 4px 10px rgba(0,0,0,0.05); overflow: hidden; border: 1px solid #e1e6eb; }}
                .header {{ background-color: #1e1b4b; color: #ffffff; padding: 24px; text-align: center; }}
                .header h2 {{ margin: 0; font-size: 20px; font-weight: 600; letter-spacing: 0.5px; }}
                .content {{ padding: 28px; }}
                .intro {{ font-size: 15px; color: #444; margin-bottom: 20px; line-height: 1.5; }}
                .info-table {{ width: 100%; border-collapse: collapse; margin-bottom: 24px; }}
                .info-table td {{ padding: 12px 16px; border-bottom: 1px solid #edf2f7; font-size: 14px; vertical-align: top; }}
                .info-table td.label {{ font-weight: 600; color: #334155; width: 35%; background-color: #f8fafc; }}
                .info-table td.value {{ color: #0f172a; }}
                .message-label {{ font-weight: 600; color: #334155; background-color: #f8fafc; padding: 10px 16px; font-size: 14px; border-bottom: none; }}
                .message-cell {{ padding: 0 16px 16px 16px; }}
                .message-box {{ background-color: #f8fafc; border-left: 4px solid #1e1b4b; padding: 14px; border-radius: 4px; font-style: italic; white-space: pre-line; color: #1e293b; font-size: 14px; line-height: 1.6; word-break: break-word; }}
                .footer {{ background-color: #f8fafc; padding: 16px; text-align: center; font-size: 12px; color: #64748b; border-top: 1px solid #edf2f7; }}
                .badge {{ display: inline-block; padding: 4px 8px; background-color: #e0e7ff; color: #1e1b4b; border-radius: 4px; font-weight: 600; font-size: 13px; }}
            </style>
        </head>
        <body>
            <div class=""container"">
                <div class=""header"">
                    <h2>Yeni Əlaqə Mesajı</h2>
                </div>
                <div class=""content"">
                    <p class=""intro"">Hörmətli komanda,<br>Veb-sayt üzərindən yeni <strong>Əlaqə Mesajı</strong> daxil olmuşdur. Məlumatlar aşağıda qeyd edilmişdir:</p>
                    
                    <table class=""info-table"">
                        <tr>
                            <td class=""label"">Müraciət Tipi</td>
                            <td class=""value""><span class=""badge"">Əlaqə Mesajı</span></td>
                        </tr>
                        <tr>
                            <td class=""label"">Ad və Soyad</td>
                            <td class=""value"">{fullName}</td>
                        </tr>
                        <tr>
                            <td class=""label"">E-poçt Ünvanı</td>
                            <td class=""value""><a href=""mailto:{email}"" style=""color: #1e1b4b; font-weight: 600; text-decoration: none;"">{email}</a></td>
                        </tr>
                        <tr>
                            <td class=""label"">Əlaqə Nömrəsi</td>
                            <td class=""value"">{phone}</td>
                        </tr>
                        <tr>
                            <td colspan=""2"" class=""message-label"">Mesaj:</td>
                        </tr>
                        <tr>
                            <td colspan=""2"" class=""message-cell"">
                                <div class=""message-box"">{message}</div>
                            </td>
                        </tr>
                    </table>
                </div>
                <div class=""footer"">
                    <p style=""margin: 0;"">Bu məktub <strong>PalidArtFlowers System</strong> tərəfindən avtomatik generasiya olunmuşdur.</p>
                </div>
            </div>
        </body>
        </html>";

        string plain = $@"HÖRMƏTLİ KOMANDA,

Veb-sayt üzərindən yeni Əlaqə Mesajı daxil olmuşdur.

MESAJ TƏFƏRRÜATLARI:
-------------------------------------------
Müraciət Tipi: Əlaqə Mesajı
Ad və Soyad  : {fullName}
E-poçt Ünvanı: {email}
Əlaqə Nömrəsi: {phone}

Mesaj:
{message}
-------------------------------------------

PalidArtFlowers Otomasyon Sistemi";

        return (html, plain);
    }
}
