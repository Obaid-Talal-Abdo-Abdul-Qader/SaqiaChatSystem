namespace TimeChatApp.Models
{
    public class Notification
    {
        // ================== Primary Key ==================
        public int Id { get; set; }

        // ================== User Reference ==================
        // The Id of the user who receives the notification
        public string? UserId { get; set; }

        // ================== Notification Content ==================
        // Short title or subject of the notification
        public string? Title { get; set; }

        // Detailed message of the notification
        public string? Message { get; set; }

        // ================== Status Tracking ==================
        // Whether the notification has been read or not
        public bool IsRead { get; set; } = false;

        // ================== Metadata ==================
        // The date and time when the notification was created
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
