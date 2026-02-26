namespace Shared.Responses;

public abstract class Response
{
    public bool Success { get; set; }
    public string Message { get; set; }
}

public class SuccessResponse(string message = "") : Response
{
    public new bool Success => true;
    private string Message { get; set; } = message;
}

public class ErrorResponse(string message = "") : Response
{
    public string Message { get; set; } = message;
    public bool Success => false;
}