namespace BlazorWebApp.Models;

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
    public string? SessionId { get; set; }
}

public class ChatResponse
{
    public string? SessionId { get; set; }
    public string? Reply { get; set; }
}
