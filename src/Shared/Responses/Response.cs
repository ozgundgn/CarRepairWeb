namespace Shared.Responses;

public class Response(string message, bool success)
{
    public bool Success { get; set; } = success;
    public string Message { get; set; } = message;
}

public class BaseResponse(string message, bool success) : Response(message, success)
{
    public static BaseResponse SuccessResponse(string message="") => new BaseResponse(message, true);
    public static BaseResponse ErrorResponse(string message="") => new BaseResponse(message, false);
}