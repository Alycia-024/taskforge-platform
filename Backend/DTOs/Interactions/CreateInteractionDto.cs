using System;
using System.ComponentModel.DataAnnotations;

namespace TaskForge.Backend.DTOs.Interactions
{
    public class CreateInteractionDto
    {
        [Required]
        public int ContractorId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public string InteractionType { get; set; } // e.g., "Inquiry", "Quote"

        [Required]
        public string Status { get; set; } // e.g., "Pending", "Converted", "Lost"

        public string Notes { get; set; }
    }
}
