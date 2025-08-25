namespace Domain.Responses;

public class SuccessResponse<T>
{
    public T Data { get; init; } = default!;
}