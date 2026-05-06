namespace TaskForge.Backend.Models
{
    public class Interaction
    {
        public int InteractionId { get; set; }

        public int CustomerId { get; set; }
        public int ContractorId { get; set; }

        public string InteractionType { get; set; } // Viewed, Contacted
        public string Status { get; set; } // New, FollowedUp, Converted, Lost

        public DateTime CreatedAt { get; set; }
        public string Notes { get; set; }

        public int LeadScore { get; set; }     // 0–100
        public bool IsHighQuality { get; set; }


        public Customer Customer { get; set; }
        public Contractor Contractor { get; set; }
    }

}
