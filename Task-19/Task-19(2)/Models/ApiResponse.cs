namespace HttpResponseHandler.Models
{
    public record ApiResponse(
        int StatusCode,
        string StatusName,
        string Message,
        object? Data,
        DateTime Timestamp
    );
}
