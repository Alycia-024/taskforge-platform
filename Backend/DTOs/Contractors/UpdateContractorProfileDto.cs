using System.ComponentModel.DataAnnotations;

namespace TaskForge.Backend.DTOs.Contractors
{
    public class UpdateContractorProfileDto
    {
        [Required]
        public string BusinessName { get; set; }

        public string ContactPerson { get; set; }
        public string Phone { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string Region { get; set; }
        public string ProjectCategory { get; set; }
        public string Services { get; set; }
    }
}
