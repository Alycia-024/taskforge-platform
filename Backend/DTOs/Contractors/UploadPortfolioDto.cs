using System.ComponentModel.DataAnnotations;

namespace TaskForge.Backend.DTOs.Contractors
{
    public class UploadPortfolioDto
    {
        [Required(ErrorMessage = "Image URL is required.")]
        public string ImageUrl { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }

        public string ProjectType { get; set; }      // Optional: e.g., "Small House", "School", etc.
        public int? CompletionYear { get; set; }     // Optional: Year the project was completed
    }
}
