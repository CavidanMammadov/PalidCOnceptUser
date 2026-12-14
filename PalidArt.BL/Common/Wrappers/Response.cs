namespace PalidArt.BL.Common.Wrappers;

public class Response<T>
{
    public T? Data { get; set; }
    public string? Message { get; set; }
    public int StatusCode { get; set; }
    public bool IsSuccess { get; set; }
    public List<string>? Errors { get; set; }

    public Response()
    {
        IsSuccess = true;
        StatusCode = 200;
        Message = "Successfully";
    }

    public Response(T data)
    {
        Data = data;
        IsSuccess = true;
        StatusCode = 200;
        Message = "Successfully";
    }

    public Response(T? data, string? message, int statusCode, bool isSuccess, List<string>? errors)
    {
        Data = data;
        Message = message;
        StatusCode = statusCode;
        IsSuccess = isSuccess;
        Errors = errors;
    }

    public static Response<T> GetSuccessResponse(T? data, string message, int statusCode = 200)
    {
        return new Response<T>(data, message, statusCode, true, null);
    }

    public static Response<T> GetFailureResponse(string message, List<string> errors, int statusCode = 400)
    {
        return new Response<T>(default, message, statusCode, false, errors);
    }
}

// Data qaytarmayan əməliyyatlar üçün (Void / NoContent əvəzi)
public class Response
{
    public string? Message { get; set; }
    public int StatusCode { get; set; }
    public bool IsSuccess { get; set; }
    public List<string>? Errors { get; set; }

    public static Response GetSuccessResponse(string message, int statusCode = 200)
    {
        return new Response { IsSuccess = true, StatusCode = statusCode, Message = message };
    }

    public static Response GetFailureResponse(string message, List<string> errors, int statusCode = 400)
    {
        return new Response { IsSuccess = false, StatusCode = statusCode, Message = message, Errors = errors };
    }
}