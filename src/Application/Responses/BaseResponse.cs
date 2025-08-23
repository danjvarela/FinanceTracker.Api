namespace Application.Responses;

public class BaseResponse
{
    public string TraceId { get; set; } = default!;
}

public class ErrorResponse : BaseResponse
{
    public List<string>? Errors { get; set; } = default!;
}

public class SuccessResponse<T> : BaseResponse
{
    public T? Data { get; set; } = default;
}
