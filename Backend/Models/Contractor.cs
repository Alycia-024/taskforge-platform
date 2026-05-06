 namespace TaskForge.Backend.Models
 {
    public class Contractor
    {
        public int ContractorId { get; set; }

        public string BusinessName { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public string Region { get; set; }
        public string ProjectCategory { get; set; } // Small, Large, Both
        public string Services { get; set; }

        public bool IsApproved { get; set; }
        public bool IsActive { get; set; }
        public bool IsVisible { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }

        public DateTime DateJoined { get; set; }
        public DateTime? LastActivityDate { get; set; }

        public ICollection<ContractorPortfolio> Portfolios { get; set; }
        public ICollection<ContractorReference> References { get; set; }
        public ICollection<Interaction> Interactions { get; set; }
    }

 }
