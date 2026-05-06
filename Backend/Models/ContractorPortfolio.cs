namespace TaskForge.Backend.Models
{
    public class ContractorPortfolio
    {
        public int PortfolioId { get; set; }

        public int ContractorId { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
        public DateTime UploadedAt { get; set; }

        public bool IsVerified { get; set; }

        public Contractor Contractor { get; set; }
    }

}
