namespace Application.Responses;

public class ErrorResponse
{
    public List<string>? Errors { get; init; }
    
    public string TraceId { get; set; } = string.Empty;
}