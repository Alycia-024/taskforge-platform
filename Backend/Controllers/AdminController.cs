using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskForge.API.Data;
using TaskForge.Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskForge.API.Data;
using TaskForge.Backend.Models;

namespace TaskForge.API.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        // 1. GET ALL CONTRACTORS (ADMIN VIEW)
        
        [HttpGet("contractors")]
        public async Task<IActionResult> GetAllContractors()
        {
            var contractors = await _context.Contractors
                .Include(c => c.Portfolios)
                .Include(c => c.References)
                .OrderByDescending(c => c.DateJoined)
                .ToListAsync();

            return Ok(contractors);
        }

       
        // 2. GET PENDING CONTRACTORS
        
        [HttpGet("contractors/pending")]
        public async Task<IActionResult> GetPendingContractors()
        {
            var pending = await _context.Contractors
                .Where(c => !c.IsApproved)
                .Include(c => c.References)
                .OrderByDescending(c => c.DateJoined)
                .ToListAsync();

            return Ok(pending);
        }

        
        // 3. APPROVE CONTRACTOR (STILL NOT VISIBLE)
        
        [HttpPut("contractors/{id}/approve")]
        public async Task<IActionResult> ApproveContractor(int id)
        {
            var contractor = await _context.Contractors.FindAsync(id);

            if (contractor == null)
                return NotFound("Contractor not found");

            contractor.IsApproved = true;
            contractor.IsActive = true;
            contractor.IsVisible = false; // IMPORTANT
            contractor.LastActivityDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Contractor approved successfully",
                contractorId = contractor.ContractorId
            });
        }

        
        // 4. DEACTIVATE CONTRACTOR
        
        [HttpPut("contractors/{id}/deactivate")]
        public async Task<IActionResult> DeactivateContractor(int id)
        {
            var contractor = await _context.Contractors.FindAsync(id);

            if (contractor == null)
                return NotFound("Contractor not found");

            contractor.IsActive = false;
            contractor.IsVisible = false;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Contractor deactivated",
                contractorId = contractor.ContractorId
            });
        }

        
        // 5. REACTIVATE CONTRACTOR
      
        [HttpPut("contractors/{id}/activate")]
        public async Task<IActionResult> ActivateContractor(int id)
        {
            var contractor = await _context.Contractors.FindAsync(id);

            if (contractor == null)
                return NotFound("Contractor not found");

            contractor.IsActive = true;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Contractor activated",
                contractorId = contractor.ContractorId
            });
        }

        
        // 6. VIEW CONTRACTOR REFERENCES (ADMIN ONLY)
       
        [HttpGet("contractors/{id}/references")]
        public async Task<IActionResult> GetContractorReferences(int id)
        {
            var references = await _context.ContractorReferences
                .Where(r => r.ContractorId == id)
                .OrderByDescending(r => r.SubmittedAt)
                .ToListAsync();

            return Ok(references);
        }

        
        // 7. VERIFY CONTRACTOR REFERENCE
        
        [HttpPut("references/{id}/verify")]
        public async Task<IActionResult> VerifyReference(int id)
        {
            var reference = await _context.ContractorReferences.FindAsync(id);

            if (reference == null)
                return NotFound("Reference not found");

            reference.IsVerified = true;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Reference verified successfully" });
        }

        
        // 8. VERIFY PORTFOLIO ITEM (FOR STEP B)
       
        [HttpPut("portfolios/{id}/verify")]
        public async Task<IActionResult> VerifyPortfolio(int id)
        {
            var portfolio = await _context.ContractorPortfolios.FindAsync(id);

            if (portfolio == null)
                return NotFound("Portfolio item not found");

            portfolio.IsVerified = true;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Portfolio verified successfully" });
        }
    }
}
