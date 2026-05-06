using System;

namespace TaskForge.Backend.Models
{
    public class ContractorReference
    {
        public int ContractorReferenceId { get; set; }

        public int ContractorId { get; set; }

        public string ReferenceName { get; set; }
        public string Phone { get; set; }
        public string ProjectDescription { get; set; }

        public bool IsVerified { get; set; }

        public DateTime SubmittedAt { get; set; }

        public Contractor Contractor { get; set; }
    }
}
