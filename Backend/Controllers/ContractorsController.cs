using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskForge.API.Data;
using TaskForge.Backend.DTOs.Contractors;
using TaskForge.Backend.Models;

namespace TaskForge.API.Controllers
{
    [ApiController]
    [Route("api/contractors")]
    [Authorize(Roles = "Contractor")]
    public class ContractorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly IPasswordHasher<Contractor> _passwordHasher;

        public ContractorsController(
            ApplicationDbContext context,
            IConfiguration config,
            IPasswordHasher<Contractor> passwordHasher)
        {
            _context = context;
            _config = config;
            _passwordHasher = passwordHasher;
        }

        // ==================================================
        // AUTH
        // ==================================================

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterContractorDto dto)
        {
            if (await _context.Contractors.AnyAsync(c => c.Username == dto.Username))
                return BadRequest("Username already exists");

            var contractor = new Contractor
            {
                Username = dto.Username,
                BusinessName = dto.BusinessName,
                ContactPerson = dto.ContactPerson,
                Phone = dto.Phone,
                Email = dto.Email,
                Region = dto.Region,
                ProjectCategory = dto.ProjectCategory,
                Services = dto.Services,
                IsApproved = false,
                IsActive = true,
                IsVisible = false,
                DateJoined = DateTime.UtcNow
            };

            contractor.PasswordHash =
                _passwordHasher.HashPassword(contractor, dto.Password);

            _context.Contractors.Add(contractor);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Registration successful. Awaiting admin approval." });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var contractor = await _context.Contractors
                .FirstOrDefaultAsync(c => c.Username == dto.Username);

            if (contractor == null || !contractor.IsActive)
                return Unauthorized("Invalid credentials");

            var result = _passwordHasher.VerifyHashedPassword(
                contractor,
                contractor.PasswordHash,
                dto.Password);

            if (result == PasswordVerificationResult.Failed)
                return Unauthorized("Invalid credentials");

            var token = GenerateJwt(contractor);

            return Ok(new
            {
                token,
                contractorId = contractor.ContractorId,
                contractor.IsApproved,
                contractor.IsVisible
            });
        }

        // ==================================================
        // PROFILE
        // ==================================================

        [HttpPut("{contractorId}/profile")]
        public async Task<IActionResult> UpdateProfile(
            int contractorId,
            RegisterContractorDto dto)
        {
            if (!IsAuthorized(contractorId)) return Forbid();

            var contractor = await _context.Contractors.FindAsync(contractorId);
            if (contractor == null) return NotFound();

            contractor.BusinessName = dto.BusinessName;
            contractor.ContactPerson = dto.ContactPerson;
            contractor.Phone = dto.Phone;
            contractor.Email = dto.Email;
            contractor.Region = dto.Region;
            contractor.ProjectCategory = dto.ProjectCategory;
            contractor.Services = dto.Services;
            contractor.LastActivityDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Profile updated successfully" });
        }

        // ==================================================
        // PASSWORD
        // ==================================================

        [HttpPut("{contractorId}/change-password")]
        public async Task<IActionResult> ChangePassword(
            int contractorId,
            ChangePasswordDto dto)
        {
            if (!IsAuthorized(contractorId)) return Forbid();

            var contractor = await _context.Contractors.FindAsync(contractorId);
            if (contractor == null) return NotFound();

            var result = _passwordHasher.VerifyHashedPassword(
                contractor,
                contractor.PasswordHash,
                dto.CurrentPassword);

            if (result == PasswordVerificationResult.Failed)
                return BadRequest("Current password is incorrect");

            contractor.PasswordHash =
                _passwordHasher.HashPassword(contractor, dto.NewPassword);

            contractor.LastActivityDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Password updated successfully" });
        }

        // ==================================================
        // PORTFOLIO
        // ==================================================

        [HttpPost("{contractorId}/portfolio")]
        public async Task<IActionResult> UploadPortfolio(
            int contractorId,
            UploadPortfolioDto dto)
        {
            if (!IsAuthorized(contractorId)) return Forbid();

            var contractor = await _context.Contractors.FindAsync(contractorId);
            if (contractor == null) return NotFound();

            if (!contractor.IsApproved)
                return BadRequest("Portfolio uploads allowed only after approval");

            var portfolio = new ContractorPortfolio
            {
                ContractorId = contractorId,
                ImageUrl = dto.ImageUrl,
                Description = dto.Description,
                UploadedAt = DateTime.UtcNow,
                IsVerified = false
            };

            _context.ContractorPortfolios.Add(portfolio);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Portfolio uploaded and pending verification" });
        }

        [HttpPut("portfolio/{portfolioId}")]
        public async Task<IActionResult> EditPortfolio(
            int portfolioId,
            UploadPortfolioDto dto)
        {
            var portfolio = await _context.ContractorPortfolios
                .Include(p => p.Contractor)
                .FirstOrDefaultAsync(p => p.PortfolioId == portfolioId);

            if (portfolio == null) return NotFound();
            if (!IsAuthorized(portfolio.ContractorId)) return Forbid();

            portfolio.ImageUrl = dto.ImageUrl;
            portfolio.Description = dto.Description;
            portfolio.IsVerified = false;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Portfolio updated. Re-verification required." });
        }

        [HttpDelete("portfolio/{portfolioId}")]
        public async Task<IActionResult> DeletePortfolio(int portfolioId)
        {
            var portfolio = await _context.ContractorPortfolios.FindAsync(portfolioId);
            if (portfolio == null) return NotFound();
            if (!IsAuthorized(portfolio.ContractorId)) return Forbid();

            _context.ContractorPortfolios.Remove(portfolio);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Portfolio deleted successfully" });
        }

        // ==================================================
        // REFERENCES
        // ==================================================

        [HttpPost("reference")]
        public async Task<IActionResult> SubmitReference(SubmitReferenceDto dto)
        {
            var contractorIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(contractorIdClaim))
                return Unauthorized();

            int contractorId = int.Parse(contractorIdClaim);

            var reference = new ContractorReference
            {
                ContractorId = contractorId,
                ReferenceName = dto.ReferenceName,
                Phone = dto.Phone,
                ProjectDescription = dto.ProjectDescription,
                IsVerified = false,
                SubmittedAt = DateTime.UtcNow
            };

            _context.ContractorReferences.Add(reference);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Reference submitted for verification" });
        }


        // ==================================================
        // HELPERS
        // ==================================================

        private bool IsAuthorized(int contractorId)
        {
            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return claimId == contractorId.ToString();
        }

        private string GenerateJwt(Contractor contractor)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, contractor.ContractorId.ToString()),
                new Claim(ClaimTypes.Name, contractor.Username),
                new Claim(ClaimTypes.Role, "Contractor")
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                _config["Jwt:Issuer"],
                _config["Jwt:Audience"],
                claims,
                expires: DateTime.UtcNow.AddHours(3),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

