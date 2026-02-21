namespace SseDemo.Models;


public class Data
{
    public required string Message { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}