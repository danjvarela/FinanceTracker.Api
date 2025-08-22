namespace Application.Responses;

public class BaseResponse
{
    public List<string>? Errors { get; set; } = default!;
}

public class BaseResponse<T> : BaseResponse
{

    public T? Data { get; set; }
}
