using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TaskForge.Backend.DTOs.Contractors
{
    public class RegisterContractorDto
    {
        [Required]
        public string Username { get; set; }       // For login

        [Required]
        public string Password { get; set; }       // Plain text for MVP

        [Required]
        public string BusinessName { get; set; }

        [Required]
        public string ContactPerson { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Region { get; set; }

        [Required]
        public string ProjectCategory { get; set; }

        public string Services { get; set; }

       
    }
}

