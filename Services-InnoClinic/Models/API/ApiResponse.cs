namespace Services.InnoClinic.Models.API;

public class ApiResponse
{
    public bool Success { get; set; }
    public object? Response { get; set; }
    public string? Message { get; set; }
    public int ErrorCode { get; set; }
    public object? Errors { get; set; }
}


public class ErrorMessage
{
    public ErrorMessage()
    {
        // empty 
    }
    public ErrorMessage(string message)
    {
        Messages.Add(message);
    }
    public List<string>? Messages { get; set; } = new List<string>();

}
