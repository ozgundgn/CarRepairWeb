namespace Shared.Responses;

public class DataResponse<T>(string message, bool success, T data) : Response(message, success)
{
    public T Data { get; set; } = data;

    public static DataResponse<T> SuccessDataResponse(T data, string message = "")
    {
        return new DataResponse<T>(message, true, data);
    }

    public static DataResponse<T?> ErrorDataResponse(string message = "")
    {
        return new DataResponse<T?>(message, false, default);
    }
}