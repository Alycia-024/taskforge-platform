using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskForge.API.Data;

namespace TaskForge.API.Controllers
{
    [ApiController]
    [Route("api/public")]
    public class PublicController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PublicController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==================================================
        // GET VISIBLE CONTRACTORS (PUBLIC)
        // ==================================================
        [HttpGet("contractors")]
        public async Task<IActionResult> GetVisibleContractors()
        {
            var contractors = await _context.Contractors
                .Where(c => c.IsVisible && c.IsActive)
                .Select(c => new
                {
                    c.ContractorId,
                    c.BusinessName,
                    c.Region,
                    c.ProjectCategory,
                    c.Services,

                    Portfolios = c.Portfolios
                        .Where(p => p.IsVerified)
                        .Select(p => new
                        {
                            p.PortfolioId,
                            p.ImageUrl,
                            p.Description,
                            p.UploadedAt
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(contractors);
        }
    }
}
