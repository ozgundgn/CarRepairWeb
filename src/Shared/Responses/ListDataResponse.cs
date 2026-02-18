namespace Shared.Responses;

public class ListDataResponse<T> : BaseResponse
{
    public List<T> Data { get; set; }

    public static ListDataResponse<T> SuccessListDataResponse(List<T> data, string message = "")
    {
        return new ListDataResponse<T> { Success = true, Data = data, Message = message };
    }

    public static ListDataResponse<T> ErrorListDataResponse(string message)
    {
        return new ListDataResponse<T> { Success = false, Message = message };
    }
}