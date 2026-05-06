using System.ComponentModel.DataAnnotations;

namespace TaskForge.Backend.DTOs.Contractors
{
    public class ContractorPortfolioDto
    {
        public int PortfolioId { get; set; }       // Id of the portfolio item
        public int ContractorId { get; set; }      // Owner contractor
        public string ImageUrl { get; set; }       // Portfolio image
        public string Description { get; set; }    // Description of work
        public DateTime UploadedAt { get; set; }   // When it was uploaded
    }
}
