namespace TaskForge.Backend.Models
{
    public class FollowUpLog
    {
        public int FollowUpLogId { get; set; }

        public int InteractionId { get; set; }
        public string Channel { get; set; } // Email / WhatsApp
        public string Message { get; set; }

        public DateTime SentAt { get; set; }
        public string SentBy { get; set; }

        public Interaction Interaction { get; set; }
    }
}
