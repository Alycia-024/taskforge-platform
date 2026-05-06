using System.ComponentModel.DataAnnotations;

namespace TaskForge.Backend.DTOs.Contractors
{
    public class SubmitReferenceDto
    {

        [Required]
        public string ReferenceName { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string ProjectDescription { get; set; }
    }
}
