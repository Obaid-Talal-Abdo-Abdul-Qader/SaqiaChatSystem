public class ChatMessage
{
    // ================== Primary Key ==================
    public int Id { get; set; }

    // ================== User Information ==================
    // The username of the sender
    public string? User { get; set; }

    // ================== Room Information ==================
    // The chat room where the message was sent
    public string? Room { get; set; }

    // ================== Message Content ==================
    // The actual text of the chat message
    public string? Message { get; set; }

    // ================== Timestamp ==================
    // The date and time when the message was created
    public DateTime Timestamp { get; set; } = DateTime.Now;
}
