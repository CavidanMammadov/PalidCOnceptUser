namespace PalidArt.BL.Common.Helpers;
public static class ExceptionMessages
{
    public static string ObjectNotFoundWithData(string objectName, string property, object value)
        => $"{objectName} tapılmadı. {property}: {value}";

    public static string NoOperationExecuted(string objectName, string operationName)
        => $"{objectName} üçün '{operationName}' əməliyyatı icra olunmadı.";

    public static string CacheItemDoesNotMatch(string objectName, string data)
        => $"{objectName} üçün {data} məlumatları uyğun gəlmir.";

    public static string DuplicateFound(string objectName, string property, object value)
        => $"{objectName} artıq mövcuddur. {property}: {value}";
}