namespace Shared.Responses;

public class ListDataResponse<T>(string message, bool success, List<T> data) : Response(message, success)
{
    public List<T> Data { get; set; } = data;

    public static ListDataResponse<T> SuccessListDataResponse(List<T> data, string message = "")
    {
        return new ListDataResponse<T>(message, false, data);
    }

    public static ListDataResponse<T?> ErrorListDataResponse(string message)
    {
        return new ListDataResponse<T?>(message, false, default);
    }
}