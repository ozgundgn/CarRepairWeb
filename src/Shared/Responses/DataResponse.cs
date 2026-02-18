namespace Shared.Responses;

public class DataResponse<T> : BaseResponse
{
    public T Data { get; set; }

    public static DataResponse<T> SuccessDataResponse(T data, string message = "")
    {
        return new DataResponse<T>
        {
            Data = data,
            Success = true,
            Message = message
        };
    }

    public static DataResponse<T> ErrorDataResponse(string message = "")
    {
        return new DataResponse<T>()
        {
            Success = false,
            Message = message
        };
    }
}